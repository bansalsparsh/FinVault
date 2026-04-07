using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NotificationService.API.Middleware;
using NotificationService.Domain.Interfaces;
using NotificationService.Infrastructure.Email;
using NotificationService.Infrastructure.Messaging.Consumers;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Persistence.Repositories;
using System.Text;
using emailTemp = NotificationService.Domain.Entities.EmailTemplate;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration)
                 .ReadFrom.Services(services)
                 .Enrich.FromLogContext());

builder.Services.AddDbContext<NotificationServiceDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(NotificationService.Application.Commands.SendEmail.SendEmailCommandHandler).Assembly));

builder.Services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();
builder.Services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<UserRegisteredConsumer>();
    x.AddConsumer<BillGeneratedConsumer>();
    x.AddConsumer<BillDueReminderConsumer>();
    x.AddConsumer<PaymentCompletedConsumer>();
    x.AddConsumer<PaymentFailedConsumer>();
    x.AddConsumer<FraudDetectedConsumer>();
    x.AddConsumer<CardExpirySoonConsumer>();
    x.AddConsumer<RewardEarnedConsumer>();

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"], "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"]!);
            h.Password(builder.Configuration["RabbitMQ:Password"]!);
        });
        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseMiddleware<ExceptionMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationServiceDbContext>();
    await db.Database.MigrateAsync();

    // Seed email templates
    var templateRepo = scope.ServiceProvider.GetRequiredService<IEmailTemplateRepository>();
    if (!await templateRepo.AnyAsync())
    {
        var templates = new[]
        {
            emailTemp.Create(
                "WelcomeEmail", "Welcome to FinVault!",
                "<h1>Welcome {{firstName}}!</h1><p>Your account has been created.</p>"),
            emailTemp.Create(
                "BillGenerated", "Your bill for {{billingMonth}} is ready",
                "<p>Bill Amount: {{totalAmount}}</p><p>Due Date: {{dueDate}}</p>"),
            emailTemp.Create(
                "BillDueReminder", "Payment reminder — due {{dueDate}}",
                "<p>Amount Due: {{amountDue}}</p><p>Due Date: {{dueDate}}</p>"),
            emailTemp.Create(
                "PaymentConfirmation", "Payment confirmed — {{amount}}",
                "<p>Payment of {{amount}} confirmed.</p><p>Payment ID: {{paymentId}}</p>"),
            emailTemp.Create(
                "PaymentFailed", "Payment failed",
                "<p>Your payment failed.</p><p>Reason: {{reason}}</p>"),
            emailTemp.Create(
                "FraudAlert", "Fraud alert on your account",
                "<p>Suspicious activity detected.</p><p>Risk Score: {{riskScore}}</p>"),
            emailTemp.Create(
                "CardExpirySoon", "Your card {{maskedNumber}} is expiring soon",
                "<p>Card {{maskedNumber}} expires {{expiryMonth}}/{{expiryYear}}</p>"),
            emailTemp.Create(
                "RewardEarned", "You earned {{pointsEarned}} reward points!",
                "<p>Points Earned: {{pointsEarned}}</p><p>Total Points: {{totalPoints}}</p>")
        };

        foreach (var template in templates)
            await templateRepo.AddAsync(template);

        await templateRepo.SaveChangesAsync();
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();