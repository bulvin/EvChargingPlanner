using FluentValidation;

namespace EvChargingPlanner.Api.Features.User.Login;

public record LoginRequest(string? Email, string? Password);

public static class LoginEndpoint
{
    public static IServiceCollection AddLogin(this IServiceCollection services)
    {
        services.AddScoped<Login>();
        services.AddScoped<IValidator<LoginRequest>, LoginValidator>();

        return services;
    }

    public static void MapLogin(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/login", async Task<IResult> (LoginRequest request, Login login,
            IValidator<LoginRequest> validator, CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var result = await login.Handle(request);
            return result switch
            {
                LoginResponse response => Results.Ok(response),
                InvalidCredentials error => Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: error.Title,
                    detail: error.Description)
            };
        })
            .WithTags("Authentication")
            .WithSummary("Sign in and receive an access token.")
            .Produces<LoginResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem();
    }
}
