namespace EvChargingPlanner.Api.Features.User.Login;

public union LoginResult(LoginResponse, InvalidCredentials);

public record LoginResponse(string AccessToken, int ExpiresIn);

public record InvalidCredentials
{
    public string Title => "Sign-in failed";
    public string Description => "We couldn't sign you in with the provided credentials.";
}
