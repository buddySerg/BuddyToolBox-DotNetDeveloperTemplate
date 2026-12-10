using System.Net;

using BTB.Core.Enums;

namespace BTB.Core.Results;

/// <summary>
/// Represents the result of HTTP API.
/// </summary>
public sealed record ApiResult<T>
{
    #region Public Properties
    /// <summary>
    /// Gets the returned value when the operation was successful.
    /// </summary>
    public T? Value { get; init; }

    /// <summary>
    /// Gets the error message when the operation failed.
    /// </summary>
    public string ErrorMessage { get; init; } = string.Empty;

    /// <summary>
    /// Gets the HTTP status code returned by the API.
    /// </summary>
    public HttpStatusCode? StatusCode { get; init; }

    /// <summary>
    /// Gets the HTTP method that was executed.
    /// </summary>
    public ApiHttpMethod? HttpMethod { get; init; }

    /// <summary>
    /// Gets the target endpoint.
    /// </summary>
    public string? Endpoint { get; init; }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Gets a value indicating whether the result represents a failure.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets a value indicating whether a valid result is available.
    /// </summary>
    public bool HasValue => IsSuccess && Value is not null;
    #endregion

    #region Constructors
    /// <summary>
    /// Creates a successful API result.
    /// </summary>
    public static ApiResult<T> Success(T value, HttpStatusCode? statusCode = HttpStatusCode.OK, ApiHttpMethod? httpMethod = null, string? endpoint = null)
    {
        return new ApiResult<T>
        {
            IsSuccess = true,
            Value = value,
            StatusCode = statusCode,
            HttpMethod = httpMethod,
            Endpoint = endpoint
        };
    }

    /// <summary>
    /// Creates a failed API result.
    /// </summary>
    public static ApiResult<T> Failure(string errorMessage, HttpStatusCode? statusCode = null, ApiHttpMethod? httpMethod = null, string? endpoint = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);

        return new ApiResult<T>
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            StatusCode = statusCode,
            HttpMethod = httpMethod,
            Endpoint = endpoint
        };
    }
    #endregion

    #region Public Methods
    public override string ToString()
    {
        return IsSuccess
            ? $"{HttpMethod} {Endpoint} succeeded. StatusCode={StatusCode}"
            : $"{HttpMethod} {Endpoint} failed. StatusCode={StatusCode}. {ErrorMessage}";
    }
    #endregion
}