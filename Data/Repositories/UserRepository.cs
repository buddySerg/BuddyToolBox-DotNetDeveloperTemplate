using BTB.Core.Repositories;
using BTB.Core.Results;
using BTB.Data.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BTB.Data.Repositories;

/// <summary>
/// Repository implementation for <see cref="User"/> entities.
/// </summary>
public class UserRepository : RepositoryBase<UserRepository>, IUserRepository
{
    // Constructor
    public UserRepository(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<UserRepository> logger) : base(dbContextFactory, logger)
    {
    }

    #region Public Methods
    /// <summary>
    /// Retrieves all users from the database.
    /// </summary>
    public async Task<Result<List<User>>> GetAllAsync()
    {
        return await ExecuteAsync(
            async (db) =>
            {
                List<User> users = await db.Users
                    .AsNoTracking()
                    .OrderBy(x => x.LastName)
                    .ThenBy(x => x.FirstName)
                        .ToListAsync();
                return Result<List<User>>.Success(users);
            },
            $"Loading users.",
            $"An error occurred while loading the users.");

    }

    /// <summary>
    /// Retrieves a single user by identifier.
    /// </summary>
    public async Task<Result<User>> GetByIdAsync(Guid userId)
    {
        return await ExecuteAsync(
            async (db) =>
                {
                    User? user = await db.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.UserId == userId);

                    if (user is null)
                    {
                        return Result<User>.NotFound($"User {userId} was not found.");
                    }
                    return Result<User>.Success(user);
                },

            $"Load user {userId}.",
            $"An error occurred while loading the user {userId}.");
    }

    public Task<Result<User>> GetByUserNameAsync(string userName)
    {
        return ExecuteAsync(
            async (db) =>
            {
                User? user = await db.Users
                    .AsNoTracking()
                    .SingleOrDefaultAsync(x => x.UserName == userName);

                if (user is null)
                {
                    return Result<User>.NotFound($"User '{userName}' not found.");
                }

                return Result<User>.Success(user);
            },
            $"Loading user {userName}.",
            $"Failed loading user {userName}.");
    }

    /// <summary>
    /// Adds a new user to the database.
    /// </summary>
    public async Task<Result<User>> AddAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return await ExecuteAsync(
            async (db) =>
            {
                db.Users.Add(user);

                await db.SaveChangesAsync();

                return Result<User>.Success(user);
            },
            $"Creating user {user.UserId}",
            $"The user {user.UserId} could not be created.");
    }

    /// <summary>
    /// Updates an existing user in the database.
    /// </summary>
    public Task<Result<User>> UpdateAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return ExecuteAsync(
            async (db) =>
            {
                User? existingUser =
                    await db.Users
                        .FirstOrDefaultAsync(
                            x => x.UserId == user.UserId);

                if (existingUser is null)
                {
                    return Result<User>.NotFound($"User {user.UserId} was not found.");
                }

                db.Entry(existingUser)
                  .CurrentValues
                  .SetValues(user);

                await db.SaveChangesAsync();

                return Result<User>.Success(existingUser);
            },
            $"Updating user {user.UserId}.",
            $"The user {user.UserId} could not be updated.");
    }

    /// <summary>
    /// Deletes a user from the database by identifier.
    /// </summary>
    public Task<Result> DeleteAsync(Guid userId)
    {
        return ExecuteAsync(
            async (db) =>
            {
                int affected = await db.Users
                    .Where(x => x.UserId == userId)
                    .ExecuteDeleteAsync();

                if (affected == 0)
                {
                    return Result.NotFound($"User {userId} was not found.");
                }

                return Result.Success();
            },
            $"Deleting user {userId}.",
            $"The user {userId} could not be deleted.");
    }
    #endregion
}