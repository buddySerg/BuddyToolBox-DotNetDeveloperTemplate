using BTB.Core.Results;

namespace BTB.Core.Repositories;

/// <summary>
/// Defines operations for sending HTTP requests and returning API results.
/// </summary>
public interface IHttpRepository
{
    /// <summary>
    /// Sends a GET request and returns the response as a single object.
    /// </summary>
    Task<ApiResult<T>> GetAsync<T>(string endpoint) where T : class;

    /// <summary>
    /// Sends a GET request and returns the response as a read-only list.
    /// </summary>
    Task<ApiResult<IReadOnlyList<T>>> GetListAsync<T>(string endpoint) where T : class;

    /// <summary>
    /// Sends a POST request without a request body and returns the response.
    /// </summary>
    Task<ApiResult<TResult>> PostAsync<TResult>(string endpoint) where TResult : class;

    /// <summary>
    /// Sends a POST request with a model and returns the response.
    /// </summary>
    Task<ApiResult<TResult>> PostAsync<TRequest, TResult>(string endpoint, TRequest requestParameter) where TResult : class;

    /// <summary>
    /// Sends a PUT request with a model and indicates whether it succeeded.
    /// </summary>
    Task<ApiResult<bool>> PutAsync<T>(string endpoint, T requestParameter);

    /// <summary>
    /// Sends a DELETE request and indicates whether it succeeded.
    /// </summary>
    Task<ApiResult<bool>> DeleteAsync(string endpoint);
}
