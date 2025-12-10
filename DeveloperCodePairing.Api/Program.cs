using DeveloperCodePairing.Application.Port;
using DeveloperCodePairing.Application.Service;
using DeveloperCodePairing.Api.Exceptions;
using DeveloperCodePairing.Api.Adapter;
using DeveloperCodePairing.Infrastructure.Adapter;
using DeveloperCodePairing.Infrastructure.Persistence.OrderRepository;
using Microsoft.AspNetCore.Mvc;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value?.Errors.Count > 0)
                        .SelectMany(e => e.Value!.Errors)
                        .Select(e => $"{string.Join(", ", context.ModelState
                            .Where(ms => ms.Value?.Errors.Contains(e) ?? false)
                            .Select(ms => ms.Key))}: {e.ErrorMessage}")
                        .ToArray();

                    var problemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "ValidationError",
                        Detail = string.Join("; ", errors),
                        Instance = Guid.NewGuid().ToString()
                    };

                    return new BadRequestObjectResult(problemDetails);
                };
            });

        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new() {
                Title = "Developer Code Pairing API",
                Version = "v1",
                Description = "API for the Developer Code Pairing application"
            });

            options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Description = "Please enter JWT token",
                Name = "Authorization",
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "bearer"
            });

            options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        builder.Services.AddAuthentication("Bearer")
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = false,
                    ClockSkew = TimeSpan.Zero
                };
            });

        builder.Services.AddAuthorization();

        builder.Services.AddScoped<CreateOrderService>();
        builder.Services.AddScoped<GetOrderService>();
        builder.Services.AddScoped<ISaveOrderPort, SaveOrderAdapter>();
        builder.Services.AddScoped<ILoadOrderPort, LoadOrderAdapter>();

        builder.Services.AddScoped<CreateOrderAdapter>();
        builder.Services.AddScoped<GetOrderAdapter>();

        builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

        builder.Services.AddGlobalExceptionHandler();

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        builder.Services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.AddDebug();
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Developer Code Pairing API v1");
                options.RoutePrefix = "swagger";
            });
        }

        app.UseGlobalExceptionHandler();

        app.UseHttpsRedirection();

        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}