using System;
using Application.Result;

namespace Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? ErrorMessage { get; private set; }
    public ErrorType ErrorType { get; private set; }

    private Result(T data)
    {
        IsSuccess = true;
        Data = data;
        ErrorType = ErrorType.None;
    }

    private Result(string errorMessage, ErrorType errorType)
    {
        IsSuccess = false;
        ErrorMessage = errorMessage;
        ErrorType = errorType;
    }

    public static Result<T> Success(T data) => new(data);
    public static Result<T> Failure(string message, ErrorType type = ErrorType.Failure) => new(message, type);
    public static Result<T> NotFound(string message) => new(message, ErrorType.NotFound);
    public static Result<T> ValidationError(string message) => new(message, ErrorType.Validation);
    public static Result<T> Conflict(string message) => new(message, ErrorType.Conflict);
}
