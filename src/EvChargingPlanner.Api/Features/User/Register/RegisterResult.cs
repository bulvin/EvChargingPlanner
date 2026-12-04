namespace EvChargingPlanner.Api.Features.User.Register;

public union RegisterResult(RegisterResponse, DuplicateEmail, InvalidRegistration);

public record RegisterResponse(Guid Id, string Email, string DisplayName);

public record DuplicateEmail;

public record InvalidRegistration(Dictionary<string, string[]> Errors);
