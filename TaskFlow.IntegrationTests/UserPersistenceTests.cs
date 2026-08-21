using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Auth.Entities;
using TaskFlow.Domain.Users.Entities;

namespace TaskFlow.IntegrationTests;

[Collection(PostgreSqlCollection.Name)]
public class UserPersistenceTests(PostgreSqlFixture database)
{
    [Fact]
    public async Task SaveChanges_WhenEmailIsDuplicated_ThrowsDatabaseException()
    {
        var email = $"duplicate-{Guid.NewGuid():N}@example.com";

        await using (var firstContext = database.CreateDbContext())
        {
            firstContext.Users.Add(CreateUser(email));
            await firstContext.SaveChangesAsync();
        }

        await using var secondContext = database.CreateDbContext();
        secondContext.Users.Add(CreateUser(email));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => secondContext.SaveChangesAsync());
    }

    [Fact]
    public async Task DeleteUser_WhenCredentialsExist_DeletesCredentialsByCascade()
    {
        var user = CreateUser($"cascade-{Guid.NewGuid():N}@example.com");
        var credentials = new AuthCredentials(
            id: 0,
            userId: 0,
            user,
            passwordHash: "test-password-hash",
            createdAt: DateTimeOffset.UtcNow);

        await using (var writeContext = database.CreateDbContext())
        {
            writeContext.AuthCredentials.Add(credentials);
            await writeContext.SaveChangesAsync();

            writeContext.Users.Remove(user);
            await writeContext.SaveChangesAsync();
        }

        await using var readContext = database.CreateDbContext();
        var credentialsExist = await readContext.AuthCredentials
            .AnyAsync(x => x.Id == credentials.Id);

        Assert.False(credentialsExist);
    }

    private static UserEntity CreateUser(string email) => new()
    {
        FirstName = "Test",
        LastName = "User",
        Email = email,
        Role = UserRole.User,
        CreatedAt = DateTimeOffset.UtcNow
    };
}
