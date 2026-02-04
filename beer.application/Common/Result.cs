using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Common
{
    public class Result<T>
    {
        public bool isSuccess { get; set; }
        public T? Data { get; set; }
        public string? errorMessage { get; set; }

        private Result(bool success, T? data, string? errorMessage)
        {
            isSuccess = success;
            this.Data = data;
            this.errorMessage = errorMessage;
        }

        public static Result<T> Success(T data)
        {
            return new Result<T>(true, data, null);
        }

        public static Result<T> Fail(string errorMessage)
        {
            return new Result<T>(false, default, errorMessage);
        }

    }
}
