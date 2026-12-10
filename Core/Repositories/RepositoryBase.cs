using BTB.Core.Results;
using BTB.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BTB.Core.Repositories;

/// <summary>
/// Provides shared repository infrastructure for database context creation,execution wrappers, and consistent exception handling.
/// </summary>
public abstract class RepositoryBase<TRepository>
{
    #region Fields
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly ILogger<TRepository> _logger;
    #endregion

    // Constructors
    protected RepositoryBase(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<TRepository> logger)
    {
        _dbContextFactory = dbContextFactory;
        _logger = logger;
    }

    #region methods
    /// <summary>
    /// Creates a new <see cref="AppDbContext"/> instance for the current operation.
    /// </summary>
    protected async Task<AppDbContext> CreateDbContextAsync()
    {
        return await _dbContextFactory.CreateDbContextAsync();
    }

    /// <summary>
    /// Executes a data operation with standardized exception handling and logging, returning a typed result.
    /// </summary>
    protected async Task<Result<T>> ExecuteAsync<T>(
        Func<AppDbContext, Task<Result<T>>> action,
        string actionDescription,
        string exceptionMessage)
    {
        try
        {
            await using AppDbContext db = await CreateDbContextAsync();

            return await action(db);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogDebug("Operation {ActionDescription} canceled. Message: {Message}", actionDescription, ex.Message);
            return Result<T>.Canceled($"{exceptionMessage} ({ex.Message})");
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error during {ActionDescription}. Message: {Message}", actionDescription, ex.Message);
            return Result<T>.Failure($"{exceptionMessage} ({ex.Message})");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during {ActionDescription}. Message: {Message}", actionDescription, ex.Message);
            return Result<T>.Failure($"{exceptionMessage} ({ex.Message})");
        }
    }

    /// <summary>
    /// Executes a data operation with standardized exception handling and logging, returning a non-generic result.
    /// </summary>
    protected async Task<Result> ExecuteAsync(
        Func<AppDbContext, Task<Result>> action,
        string actionDescription,
        string exceptionMessage)
    {
        try
        {
            await using AppDbContext db = await CreateDbContextAsync();

            return await action(db);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogDebug("Operation {ActionDescription} canceled. Message: {Message}", actionDescription, ex.Message);
            return Result.Canceled();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error during {ActionDescription}. Message: {Message}", actionDescription, ex.Message);
            return Result.Failure($"{exceptionMessage}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during {ActionDescription}. Message: {Message}", actionDescription, ex.Message);
            return Result.Failure($"{exceptionMessage}");
        }
    }
    #endregion
}
