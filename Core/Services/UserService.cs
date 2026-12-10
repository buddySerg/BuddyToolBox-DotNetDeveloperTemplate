using BTB.Core.Helpers;
using BTB.Core.Results;
using BTB.Data.Entities;
using BTB.Data.Repositories;

namespace BTB.Core.Services;

/// <summary>
/// Coordinates user operations and delegates persistence and password handling 
/// to the configured repository and encryption service.
/// </summary>
public class UserService : IUserService
{
    #region Private Fields
    private readonly IUserRepository _repository;
    private readonly IEncryptionService _encryptionService;
    #endregion

    // Constructor
    public UserService(IUserRepository repository, IEncryptionService encryptionService)
    {
        _repository = repository;
        _encryptionService = encryptionService;
    }

    #region Public Methods
    /// <summary>
    /// Retrieves all users.
    /// </summary>
    public Task<Result<List<User>>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    /// <summary>
    /// Retrieves a user by userId.
    /// </summary>
    public Task<Result<User>> GetByIdAsync(Guid userId)
    {
        return _repository.GetByIdAsync(userId);
    }

    /// <summary>
    /// Authenticates an active user using their username and password.
    /// </summary>
    public async Task<Result<User>> LoginAsync(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            return Result<User>.Unauthorized("Invalid username or password.");
        }

        Result<User> userResult = await _repository.GetByUserNameAsync(userName);

        if (!userResult.TryGetValue(out User? user) || user is null || !user.IsActive)
        {
            return Result<User>.Unauthorized("Invalid username or password.");
        }

        string? storedPassword = _encryptionService.Decrypt(user.UserPassword);

        if (!string.Equals(password, storedPassword, StringComparison.Ordinal))
        {
            return Result<User>.Unauthorized("Invalid username or password.");
        }

        return Result<User>.Success(user);
    }

    /// <summary>
    /// Assigns a new userId, encrypts a password, and adds the user to the repository.
    /// </summary>
    public async Task<Result<User>> CreateAsync(User user, string? password)
    {
        user.UserId = Guid.NewGuid();

        if (!string.IsNullOrWhiteSpace(password))
        {
            user.UserPassword = _encryptionService.Encrypt(password);
        }

        return await _repository.AddAsync(user);
    }

    /// <summary>
    /// Updates a user and encrypts the password when a non-empty password is supplied.
    /// </summary>
    public async Task<Result<User>> UpdateAsync(User user, string? password)
    {
        if (!string.IsNullOrWhiteSpace(password))
        {
            user.UserPassword = _encryptionService.Encrypt(password);
        }

        return await _repository.UpdateAsync(user);
    }

    /// <summary>
    /// Determines whether at least one active user has a non-empty password.
    /// </summary>
    public async Task<Result<bool>> IsLoginRequiredAsync()
    {
        Result<List<User>> result = await _repository.GetAllAsync();

        if (!result.TryGetValue(out List<User>? users) || users is null)
        {
            return Result<bool>.Success(false);
        }

        bool required = users.Any(user => user.IsActive && !string.IsNullOrWhiteSpace(user.UserPassword));

        return Result<bool>.Success(required);
    }
    #endregion
}