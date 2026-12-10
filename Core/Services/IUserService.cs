using BTB.Core.Results;
using BTB.Data.Entities;

namespace BTB.Core.Services;

/// <summary>
/// Provides operations for retrieving, authenticating, and managing users.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves all users.
    /// </summary>
    Task<Result<List<User>>> GetAllAsync();

    /// <summary>
    /// Retrieves a user by ID.
    /// </summary>
    Task<Result<User>> GetByIdAsync(Guid userId);

    /// <summary>
    /// Authenticates a user.
    /// </summary>
    Task<Result<User>> LoginAsync(string userName, string password);

    /// <summary>
    /// Creates a user.
    /// </summary>
    Task<Result<User>> CreateAsync(User user, string? password);

    /// <summary>
    /// Updates a user.
    /// </summary>
    Task<Result<User>> UpdateAsync(User user, string? password);

    /// <summary>
    /// Determines whether login is required.
    /// </summary>
    Task<Result<bool>> IsLoginRequiredAsync();
}