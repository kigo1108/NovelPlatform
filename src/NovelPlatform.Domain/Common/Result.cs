using System.Collections.Generic;
using NovelPlatform.Domain.Exceptions;

namespace NovelPlatform.Domain.Common;

public class Result
{
    public bool IsSuccess { get; init; }
    public Error? Error { get; init; }

    public static Result Ok() => new() { IsSuccess = true };

    public static Result Fail(Error error) => new() { IsSuccess = false, Error = error };

    public static Result Exception() => new()
    {
        IsSuccess = false,
        Error = new Error(ErrorCode.InternalServerError, "Lỗi hệ thống, vui lòng thử lại sau")
    };
}

public class Result<T> : Result
{
    public T? Data { get; set; }

    public static Result<T> Ok(T data) => new() { IsSuccess = true, Data = data };

    public new static Result<T> Fail(Error error) => new() { IsSuccess = false, Error = error };

    public new static Result<T> Exception() => new()
    {
        IsSuccess = false,
        Error = new Error(ErrorCode.InternalServerError, "Lỗi hệ thống, vui lòng thử lại sau")
    };
}

public class ResultItems<T>
{
    public List<T> Items { get; set; } = new List<T>();
}

public class ResultPaging<T>
{
    public List<T> Items { get; set; } = new List<T>();
    public Paginations Pagination { get; set; } = new();
    
    public class Paginations
    {
        public int TotalCount { get; set; } = 0;
        public int TotalPage { get; set; } = 0;
    }

    public ResultPaging<T> SetResponsePaging(List<T> items, int count, int pageSize)
    {
        Items = items;
        Pagination = new()
        {
            TotalCount = count,
            TotalPage = pageSize == 0 ? 1 : (count % pageSize == 0 ? count / pageSize : count / pageSize + 1)
        };
        return this;
    }
}
