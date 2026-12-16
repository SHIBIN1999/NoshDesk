using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application;
using BoutiquePOS.Domain.Interfaces;
using BoutiquePOS.Infrastructure;
using BoutiquePOS.Infrastructure.Integrations;
using BoutiquePOS.Infrastructure.MultiTenancy;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters
            .Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();

// Swagger + JWT Bearer support (dev tooling only — lets you Authorize once in Swagger UI
// and have the token auto-attached to every request instead of hitting 401s).
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your JWT token. Example: \"Bearer eyJhbGciOi...\""
    });

    // Fix for Phase 9/10 Known Gap: Swagger's Authorize dialog previously only
    // attached the JWT. Every tenant-scoped GET silently returned an empty list
    // because X-Tenant-Slug was never sent. This adds a second field to the
    // Authorize dialog for it, attached to every request from then on.
    options.AddSecurityDefinition("TenantSlug", new OpenApiSecurityScheme
    {
        Name = "X-Tenant-Slug",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Enter your tenant's slug (e.g. \"abc-boutique\"). Required on every tenant-scoped request."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
        },
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "TenantSlug"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Phase 10 — Commerce Integrations
// Registered here rather than inside AddInfrastructure(...) to keep this phase's
// wiring isolated and easy to review/remove as a single block; feel free to move
// these into Infrastructure/DependencyInjection.cs alongside the other AddInfrastructure
// registrations if you'd rather keep Program.cs untouched going forward.
builder.Services.AddHttpClient<ShopifyApiClient>();
builder.Services.AddScoped<ICredentialEncryptionService, CredentialEncryptionService>();
builder.Services.AddScoped<IEcommerceConnector, ShopifyConnector>();
builder.Services.AddScoped<IEcommerceConnector, WooCommerceConnector>();
builder.Services.AddScoped<INotificationSender, WhatsAppNotificationSender>();

// NoshDesk Day 1 — role strings converted from the BoutiquePOS hierarchy to the
// Board/Owner/Manager/Salesperson hierarchy (UserRole enum). Mapping:
//   SuperAdmin -> SuperAdmin, BoutiqueOwner -> Owner, StoreManager -> Manager, Cashier -> Salesperson
// Board is the new top operational role (sits above Owner per the RFP / Board Training) and is
// therefore included everywhere Owner previously was, plus its own future Board-only policy.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(PolicyNames.RequireSuperAdmin, policy =>
        policy.RequireRole("SuperAdmin"));

    options.AddPolicy(PolicyNames.RequireBoard, policy =>
        policy.RequireRole("Board", "SuperAdmin"));

    options.AddPolicy(PolicyNames.RequireOwner, policy =>
        policy.RequireRole("Board", "Owner", "SuperAdmin"));

    options.AddPolicy(PolicyNames.RequireManager, policy =>
        policy.RequireRole("Manager", "Board", "Owner", "SuperAdmin"));

    options.AddPolicy(PolicyNames.RequireCashier, policy =>
        policy.RequireRole("Salesperson", "Manager", "Board", "Owner", "SuperAdmin"));

    // Phase 8 — Supplier Management
    options.AddPolicy(PolicyNames.OwnerOrManager, policy =>
        policy.RequireRole("Board", "Owner", "Manager", "SuperAdmin"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        // NoshDesk Day 2 fix: AllowedOrigins now accepts a comma-separated list instead of
        // a single origin. Vite picks the next free port (5174, 5175, ...) whenever 5173 is
        // already in use by another running dev server, and the previous single-origin
        // config rejected every port except exactly 5173 with a CORS error that looked like
        // a backend bug but was actually just a port mismatch. A short list of the likely
        // ports removes that whole class of "why is login blocked" report.
        var origins = (builder.Configuration["AllowedOrigins"] ?? "http://localhost:5173")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// NoshDesk Day 1 — seed the "NuttyNosh Demo" tenant (idempotent: no-ops if it already
// exists). Required for the Day 1 validation gate ("NoshDesk tenant + sample data are
// created") and for the Day 2/Day 3 demos, which assume this tenant's data exists.
await BoutiquePOS.Infrastructure.Persistence.Seed.NoshDeskSeedData.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global exception handling — maps FluentValidation's ValidationException (thrown by
// ValidationBehaviour in the MediatR pipeline) to a clean 400 instead of an unhandled 500
// with a leaked stack trace. This is a cross-cutting fix, not phase-specific: it protects
// every controller (Auth, GoodsReceipts, PurchaseOrders, Suppliers, etc.) whenever a
// FluentValidation rule fails before a handler even runs.
//
// Phase 10 adds a second branch, using the same reflection-based type-name check, for
// NotFoundException (BoutiquePOS.Application.Common.Exceptions.NotFoundException) so
// "record not found" lookups (provider, mapping, sync log, external order) return a
// clean 404 instead of falling through to the generic 500 below.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = feature?.Error;

        if (exception is not null && exception.GetType().Name == "ValidationException")
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            // Try to pull a structured Errors collection off the exception via reflection,
            // since the exact shape of the custom ValidationException isn't referenced here.
            var errorsProperty = exception.GetType().GetProperty("Errors");
            var errorsValue = errorsProperty?.GetValue(exception);

            await context.Response.WriteAsJsonAsync(new
            {
                error = "One or more validation failures occurred.",
                errors = errorsValue,
            });
            return;
        }

        // Phase 10 — NotFoundException -> 404
        if (exception is not null && exception.GetType().Name == "NotFoundException")
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "application/json";

            var messageProperty = exception.GetType().GetProperty("Message");
            var messageValue = messageProperty?.GetValue(exception) as string ?? "The requested resource was not found.";

            await context.Response.WriteAsJsonAsync(new
            {
                error = messageValue,
            });
            return;
        }

        // Any other unhandled exception — still a clean 500, but without a raw stack trace
        // leaking to the client (the full exception is still logged server-side by ASP.NET).
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            error = "An unexpected error occurred. Please try again or contact support.",
        });
    });
});

app.UseCors("AllowFrontend");
app.UseMiddleware<TenantResolverMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "BoutiquePOS API",
    version = "Phase 10",
    time = DateTime.UtcNow,
}));

app.MapControllers();

app.Run();
