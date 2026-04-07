using MassTransit;
using MediatR;
using PaymentService.Application.Commands.CompletePayment;
using PaymentService.Application.Commands.EvaluateRisk;
using PaymentService.Application.Commands.ReversePayment;
using FinVault.Shared.Contracts.Payment.Events;

namespace PaymentService.Application.Sagas;

public class PaymentSagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; } = default!;
    public Guid PaymentId { get; set; }
    public Guid UserId { get; set; }
    public Guid CardId { get; set; }
    public Guid BillId { get; set; }
    public decimal Amount { get; set; }
    public decimal RiskScore { get; set; }
    public bool OtpRequired { get; set; }
    public string? CompensationReason { get; set; }
}

public class PaymentSagaStateMachine : MassTransitStateMachine<PaymentSagaState>
{
    public State Initiated { get; private set; } = default!;
    public State RiskCheckPassed { get; private set; } = default!;
    public State Processing { get; private set; } = default!;
    public State Completed { get; private set; } = default!;
    public State Failed { get; private set; } = default!;

    public Event<PaymentInitiatedEvent> PaymentInitiated { get; private set; } = default!;
    public Event<OtpVerifiedEvent> OtpVerified { get; private set; } = default!;
    public Event<ProcessPaymentEvent> ProcessPayment { get; private set; } = default!;

    public PaymentSagaStateMachine(IMediator mediator)
    {
        InstanceState(x => x.CurrentState);

        Event(() => PaymentInitiated, x =>
            x.CorrelateById(ctx => ctx.Message.CorrelationId));

        Event(() => OtpVerified, x =>
            x.CorrelateById(ctx => ctx.Message.CorrelationId));

        Event(() => ProcessPayment, x =>
            x.CorrelateById(ctx => ctx.Message.CorrelationId));

        // Step 1 — Payment Initiated → Evaluate Risk
        Initially(
            When(PaymentInitiated)
                .Then(ctx =>
                {
                    ctx.Saga.PaymentId = ctx.Message.PaymentId;
                    ctx.Saga.UserId = ctx.Message.UserId;
                    ctx.Saga.CardId = ctx.Message.CardId;
                    ctx.Saga.BillId = ctx.Message.BillId;
                    ctx.Saga.Amount = ctx.Message.Amount;
                })
                .TransitionTo(Initiated)
                .ThenAsync(async ctx =>
                {
                    var result = await mediator.Send(new EvaluateRiskCommand(
                        ctx.Saga.PaymentId,
                        ctx.Saga.UserId,
                        ctx.Saga.Amount));

                    ctx.Saga.RiskScore = result.Score;
                    ctx.Saga.OtpRequired = result.RequiresOTP;

                    if (result.IsBlocked)
                    {
                        ctx.Saga.CompensationReason = $"Risk score {result.Score} blocked";
                        await ctx.TransitionToState(Failed);
                    }
                    else
                    {
                        await ctx.TransitionToState(RiskCheckPassed);

                        if (result.IsAutoApproved)
                        {
                            await mediator.Send(new CompletePaymentCommand(
                                ctx.Saga.PaymentId, ctx.Saga.UserId));
                            await ctx.TransitionToState(Completed);
                        }
                    }
                })
        );

        // Step 2 — OTP Verified → Complete Payment
        During(RiskCheckPassed,
            When(OtpVerified)
                .TransitionTo(Processing)
                .ThenAsync(async ctx =>
                {
                    try
                    {
                        await mediator.Send(new CompletePaymentCommand(
                            ctx.Saga.PaymentId, ctx.Saga.UserId));
                        await ctx.TransitionToState(Completed);
                    }
                    catch (Exception ex)
                    {
                        ctx.Saga.CompensationReason = ex.Message;
                        await mediator.Send(new ReversePaymentCommand(
                            ctx.Saga.PaymentId, ctx.Saga.UserId, ex.Message));
                        await ctx.TransitionToState(Failed);
                    }
                })
        );

        // Step 3 — Process Payment directly
        During(RiskCheckPassed,
            When(ProcessPayment)
                .TransitionTo(Processing)
                .ThenAsync(async ctx =>
                {
                    try
                    {
                        await mediator.Send(new CompletePaymentCommand(
                            ctx.Saga.PaymentId, ctx.Saga.UserId));
                        await ctx.TransitionToState(Completed);
                    }
                    catch (Exception ex)
                    {
                        ctx.Saga.CompensationReason = ex.Message;
                        await mediator.Send(new ReversePaymentCommand(
                            ctx.Saga.PaymentId, ctx.Saga.UserId, ex.Message));
                        await ctx.TransitionToState(Failed);
                    }
                })
        );
    }
}