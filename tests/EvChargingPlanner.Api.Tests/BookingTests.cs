using EvChargingPlanner.Api.Features.User.Register;
using System.Net;
using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Features.Reservation.Booking;
using EvChargingPlanner.Api.Features.Reservation.GetBookings;
using EvChargingPlanner.Api.Features.User.Login;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EvChargingPlanner.Api.Tests;

[Collection("Database")]
public class BookingTests(DatabaseFixture fixture)
{
    private ApiFactory Factory => fixture.Factory;
    
    [Fact]
    public async Task Booking_persists_owner_and_times()
    {
        var user = await TestData.User(Factory);
        var charger = await TestData.Charger(Factory);
        var start = FixedClock.Now.AddDays(1);
        var response = await user.Client.PostAsJsonAsync("/bookings", new BookingRequest(charger.Id, start, 2));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = await response.Content.ReadFromJsonAsync<Guid>();
        using var scope = Factory.Services.CreateScope();
        var saved = await scope.ServiceProvider.GetRequiredService<PlannerDbContext>().Reservations.SingleAsync(r => r.Id == id);
        Assert.Equal(user.Id, saved.UserId);
        Assert.Equal(start, saved.StartsAt);
        Assert.Equal(2, saved.DurationHours);
    }

    [Fact]
    public async Task Booking_rejects_overlapping_slot()
    {
        var user = await TestData.User(Factory);
        var charger = await TestData.Charger(Factory);
        var start = FixedClock.Now.AddDays(1);
        await TestData.Reservation(Factory, user.Id, charger.Id, start);

        var response = await user.Client.PostAsJsonAsync("/bookings",
            new BookingRequest(charger.Id, start.AddMinutes(30), 1));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Booking_allows_adjacent_slot()
    {
        var user = await TestData.User(Factory);
        var charger = await TestData.Charger(Factory);
        var start = FixedClock.Now.AddDays(1);
        await TestData.Reservation(Factory, user.Id, charger.Id, start);

        var response = await user.Client.PostAsJsonAsync("/bookings",
            new BookingRequest(charger.Id, start.AddHours(1), 1));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Booking_returns_not_found_for_missing_charger()
    {
        var user = await TestData.User(Factory);

        var response = await user.Client.PostAsJsonAsync("/bookings",
            new BookingRequest(Guid.NewGuid(), FixedClock.Now.AddDays(1), 1));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 7)]
    public async Task Invalid_booking_is_rejected(int hoursFromNow, int duration)
    {
        var user = await TestData.User(Factory);
        var charger = await TestData.Charger(Factory);
        Assert.Equal(HttpStatusCode.BadRequest, (await user.Client.PostAsJsonAsync("/bookings",
            new BookingRequest(charger.Id, FixedClock.Now.AddHours(hoursFromNow), duration))).StatusCode);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-3)]
    public async Task Started_booking_cannot_be_cancelled(int hours)
    {
        var user = await TestData.User(Factory);
        var charger = await TestData.Charger(Factory);
        var reservation = await TestData.Reservation(Factory, user.Id, charger.Id, FixedClock.Now.AddHours(hours));
        Assert.Equal(HttpStatusCode.Conflict, (await user.Client.DeleteAsync($"/bookings/{reservation.Id}")).StatusCode);
    }

    [Fact]
    public async Task Users_cannot_cancel_or_list_other_users_bookings()
    {
        var owner = await TestData.User(Factory);
        var other = await TestData.User(Factory);
        var charger = await TestData.Charger(Factory);
        var reservation = await TestData.Reservation(Factory, owner.Id, charger.Id, FixedClock.Now.AddDays(1));
        Assert.Equal(HttpStatusCode.NotFound, (await other.Client.DeleteAsync($"/bookings/{reservation.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.Client.DeleteAsync($"/bookings/{Guid.NewGuid()}")).StatusCode);
        Assert.Empty((await other.Client.GetFromJsonAsync<GetBookingsResponse>("/bookings"))!.Items);
    }
}

[Collection("Database")]
public sealed class AuthenticationTests(DatabaseFixture fixture)
{
    [Fact]
    public async Task Registration_creates_user()
    {
        using var client = fixture.Factory.CreateClient();
        var email = $"{Guid.NewGuid():N}@example.com";
        var request = new RegisterRequest(email, TestData.Password, "Alice");

        var response = await client.PostAsJsonAsync("/register", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = (await response.Content.ReadFromJsonAsync<RegisterResponse>())!;
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(email, user.Email);
        Assert.Equal("Alice", user.DisplayName);
    }

    [Fact]
    public async Task Registration_rejects_duplicate_email()
    {
        using var client = fixture.Factory.CreateClient();
        var request = new RegisterRequest($"{Guid.NewGuid():N}@example.com", TestData.Password, "Alice");
        var first = await client.PostAsJsonAsync("/register", request);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var duplicate = await client.PostAsJsonAsync("/register", request);

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task Login_returns_access_token_for_valid_credentials()
    {
        using var client = fixture.Factory.CreateClient();
        var email = $"{Guid.NewGuid():N}@example.com";
        var registration = await client.PostAsJsonAsync("/register", new RegisterRequest(email, TestData.Password, "Alice"));
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var response = await client.PostAsJsonAsync("/login", new LoginRequest(email, TestData.Password));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var token = (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
        Assert.False(string.IsNullOrWhiteSpace(token.AccessToken));
        Assert.True(token.ExpiresIn > 0);
    }
}

