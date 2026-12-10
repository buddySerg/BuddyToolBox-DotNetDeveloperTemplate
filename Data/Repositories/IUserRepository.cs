using BTB.Core.Results;
using BTB.Data.Entities;

namespace BTB.Data.Repositories;

/// <summary>
/// Provides persistence operations for <see cref="User"/> entities.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Retrieves all users ordered by last name and first name.
    /// </summary>
    Task<Result<List<User>>> GetAllAsync();

    /// <summary>
    /// Retrieves a user by its identifier.
    /// </summary>
    Task<Result<User>> GetByIdAsync(Guid userId);

    /// <summary>
    /// Retrieves a user by username.
    /// </summary>
    Task<Result<User>> GetByUserNameAsync(string userName);

    /// <summary>
    /// Creates a new user in the data store.
    /// </summary>
    Task<Result<User>> AddAsync(User user);

    /// <summary>
    /// Updates an existing user in the data store.
    /// </summary>
    Task<Result<User>> UpdateAsync(User user);

    /// <summary>
    /// Deletes a user by its identifier.
    /// </summary>
    Task<Result> DeleteAsync(Guid userId);
}