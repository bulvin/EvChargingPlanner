using FluentValidation;

namespace EvChargingPlanner.Api.Features.User.Register;

public record RegisterRequest(string? Email, string? Password, string? DisplayName);

public static class RegisterEndpoint
{
    public static IServiceCollection AddRegister(this IServiceCollection services)
    {
        services.AddScoped<Register>();
        services.AddScoped<IValidator<RegisterRequest>, RegisterValidator>();

        return services;
    }

    public static void MapRegister(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/register", async Task<IResult> (RegisterRequest request, Register register, IValidator<RegisterRequest> validator, CancellationToken cancellationToken) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            return await register.Handle(request) switch
            {
                RegisterResponse response => Results.Created("/profile", response),
                DuplicateEmail => Results.Problem(statusCode: StatusCodes.Status409Conflict,
                    title: "Email address already registered"),
                InvalidRegistration invalid => Results.ValidationProblem(invalid.Errors)
            };
        })
            .WithTags("Authentication")
            .WithSummary("Create a user account.")
            .Produces<RegisterResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
