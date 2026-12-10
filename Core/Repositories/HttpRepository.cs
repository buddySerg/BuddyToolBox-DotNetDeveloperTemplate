using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

using BTB.Core.Enums;
using BTB.Core.Results;

using Microsoft.Extensions.Logging;

namespace BTB.Core.Repositories;

/// <summary>
/// Sends HTTP requests and converts responses into <see cref="ApiResult{T}"/> values.
/// </summary>
public sealed class HttpRepository : IHttpRepository
{
    #region Private Fields
    private readonly HttpClient _httpClient;

    private readonly ILogger<HttpRepository> _logger;

    private static readonly JsonSerializerOptions _options =
        new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

    #endregion

    // Constructor
    public HttpRepository(HttpClient httpClient, ILogger<HttpRepository> logger)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(logger);

        _httpClient = httpClient;
        _logger = logger;
    }

    #region Public Methods

    public async Task<ApiResult<T>> GetAsync<T>(string endpoint) where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                return CreateFailureResult<T>(response, ApiHttpMethod.Get, endpoint);
            }

            T? result = await response.Content.ReadFromJsonAsync<T>(_options);

            if (result is null)
            {
                return CreateEmptyResult<T>(response, ApiHttpMethod.Get, endpoint);
            }

            return ApiResult<T>.Success(result, response.StatusCode, ApiHttpMethod.Get, endpoint);
        }
        catch (Exception ex)
        {
            return CreateExceptionResult<T>(ex, ApiHttpMethod.Get, endpoint);
        }
    }

    public async Task<ApiResult<IReadOnlyList<T>>> GetListAsync<T>(string endpoint) where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                return CreateFailureResult<IReadOnlyList<T>>(response, ApiHttpMethod.Get, endpoint);
            }

            List<T>? result = await response.Content.ReadFromJsonAsync<List<T>>(_options);

            return ApiResult<IReadOnlyList<T>>.Success(result ?? [], response.StatusCode, ApiHttpMethod.Get, endpoint);
        }
        catch (Exception ex)
        {
            return CreateExceptionResult<IReadOnlyList<T>>(ex, ApiHttpMethod.Get, endpoint);
        }
    }

    public async Task<ApiResult<TResult>> PostAsync<TResult>(string endpoint) where TResult : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        try
        {
            using HttpResponseMessage response = await _httpClient.PostAsync(endpoint, null);

            if (!response.IsSuccessStatusCode)
            {
                return CreateFailureResult<TResult>(response, ApiHttpMethod.Post, endpoint);
            }

            TResult? result = await response.Content.ReadFromJsonAsync<TResult>(_options);

            if (result is null)
            {
                return CreateEmptyResult<TResult>(response, ApiHttpMethod.Post, endpoint);
            }

            return ApiResult<TResult>.Success(result, response.StatusCode, ApiHttpMethod.Post, endpoint);
        }
        catch (Exception ex)
        {
            return CreateExceptionResult<TResult>(ex, ApiHttpMethod.Post, endpoint);
        }
    }

    public async Task<ApiResult<TResult>> PostAsync<TRequest, TResult>(string endpoint, TRequest requestParameter) where TResult : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentNullException.ThrowIfNull(requestParameter);

        try
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(endpoint, requestParameter, _options);

            if (!response.IsSuccessStatusCode)
            {
                return CreateFailureResult<TResult>(response, ApiHttpMethod.Post, endpoint);
            }

            TResult? result = await response.Content.ReadFromJsonAsync<TResult>(_options);

            if (result is null)
            {
                return CreateEmptyResult<TResult>(response, ApiHttpMethod.Post, endpoint);
            }

            return ApiResult<TResult>.Success(result, response.StatusCode, ApiHttpMethod.Post, endpoint);
        }
        catch (Exception ex)
        {
            return CreateExceptionResult<TResult>(ex, ApiHttpMethod.Post, endpoint);
        }
    }

    public async Task<ApiResult<bool>> PutAsync<T>(string endpoint, T requestParameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentNullException.ThrowIfNull(requestParameter);

        try
        {
            using HttpResponseMessage response = await _httpClient.PutAsJsonAsync(endpoint, requestParameter, _options);

            if (!response.IsSuccessStatusCode)
            {
                return CreateFailureResult<bool>(response, ApiHttpMethod.Put, endpoint);
            }

            return ApiResult<bool>.Success(true, response.StatusCode, ApiHttpMethod.Put, endpoint);

        }
        catch (Exception ex)
        {
            return CreateExceptionResult<bool>(ex, ApiHttpMethod.Put, endpoint);
        }
    }

    public async Task<ApiResult<bool>> DeleteAsync(string endpoint)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        try
        {
            using HttpResponseMessage response = await _httpClient.DeleteAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                return CreateFailureResult<bool>(response, ApiHttpMethod.Delete, endpoint);
            }

            return ApiResult<bool>.Success(true, response.StatusCode, ApiHttpMethod.Delete, endpoint);
        }
        catch (Exception ex)
        {
            return CreateExceptionResult<bool>(ex, ApiHttpMethod.Delete, endpoint);
        }
    }
    #endregion

    #region Private Methods
    private static ApiResult<T> CreateEmptyResult<T>(HttpResponseMessage response, ApiHttpMethod method, string endpoint)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        return ApiResult<T>.Failure("Response body was empty.", response.StatusCode, method, endpoint);
    }
    private static ApiResult<T> CreateFailureResult<T>(HttpResponseMessage response, ApiHttpMethod method, string endpoint)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        string errorMessage =
            $"{method} '{endpoint}' failed. " +
            $"StatusCode {(int)response.StatusCode} " +
            $"({response.StatusCode}). " +
            $"{response.ReasonPhrase ?? "Request failed"}.";

        return ApiResult<T>.Failure(errorMessage, response.StatusCode, method, endpoint);
    }
    private ApiResult<T> CreateExceptionResult<T>(Exception exception, ApiHttpMethod method, string endpoint)
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        _logger.LogError(exception, "{Method} {Endpoint} failed.", method, endpoint);

        return ApiResult<T>.Failure(exception.Message, null, method, endpoint);
    }
    #endregion
}