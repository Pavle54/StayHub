using Microsoft.AspNetCore.Identity;

namespace Market.Infrastructure.Database.Seeders;

internal static class AccommodationOwnerSeeder
{
    public const string FirstOwnerEmail = "vlasnik1@stayhub.test";
    public const string SecondOwnerEmail = "vlasnik2@stayhub.test";
    public const string DemoPassword = "StayHubDemo123!";

    public static async Task SeedAsync(DatabaseContext context)
    {
        string[] emails = [FirstOwnerEmail, SecondOwnerEmail];
        var existingEmails = await context.Users
            .Where(user => emails.Contains(user.Email))
            .Select(user => user.Email)
            .ToListAsync();
        var hasher = new PasswordHasher<MarketUserEntity>();

        foreach (var email in emails.Except(existingEmails, StringComparer.OrdinalIgnoreCase))
        {
            var owner = new MarketUserEntity
            {
                Firstname = "Demo",
                Lastname = email == FirstOwnerEmail ? "Vlasnik 1" : "Vlasnik 2",
                Email = email,
                IsAccommodationOwner = true
            };
            owner.PasswordHash = hasher.HashPassword(owner, DemoPassword);
            context.Users.Add(owner);
        }

        await context.SaveChangesAsync();
    }
}
