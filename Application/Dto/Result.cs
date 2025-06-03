using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public record Result<T>
    {
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;
        public bool Status { get; set; } = false;
        public static Result<T> Success(T data, string message = "Success") =>
      new Result<T> { Status = true, Data = data, Message = message };

        public static Result<T> Failure(string message) =>
            new Result<T> { Status = false, Data = default, Message = message };

    }
}
