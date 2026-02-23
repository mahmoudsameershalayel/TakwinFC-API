using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.DomainEntities
{
    public class ResponseResult<TResult>
    {
        public ResultCode? Result { get; set; }
        public TResult? Data { get; set; }
        public object? TestSchema { get; set; }

        // Success responses
        public static ResponseResult<TResult> Success(TResult data, string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Success, message),
                Data = data
            };
        }

        public static ResponseResult<TResult> Success(string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Success, message)
            };
        }

        // Created responses
        public static ResponseResult<TResult> Created(TResult data, string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Created, message),
                Data = data
            };
        }

        public static ResponseResult<TResult> Created(string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Created, message)
            };
        }

        // BadRequest responses
        public static ResponseResult<TResult> BadRequest(string message)
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.BadRequest, message)
            };
        }

        public static ResponseResult<TResult> BadRequest(List<string> errors)
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.BadRequest, string.Join("; ", errors))
            };
        }

        public static ResponseResult<TResult> BadRequest(IEnumerable<string> errors)
        {
            return BadRequest(errors.ToList());
        }

        // Unauthorized responses
        public static ResponseResult<TResult> Unauthorized(string message = "Unauthorized access")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Unauthorized, message)
            };
        }

        // Forbidden responses
        public static ResponseResult<TResult> Forbidden(string message = "Access forbidden")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Forbidden, message)
            };
        }

        // NotFound responses
        public static ResponseResult<TResult> NotFound(string message = "Resource not found")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.NotFound, message)
            };
        }

        public static ResponseResult<TResult> NotFound(TResult data, string message = "Resource not found")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.NotFound, message),
                Data = data
            };
        }

        // Conflict responses
        public static ResponseResult<TResult> Conflict(string message)
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.Conflict, message)
            };
        }

        // InternalServerError responses
        public static ResponseResult<TResult> InternalServerError(string message = "An internal server error occurred")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(ResultCodeStatus.InternalServerError, message)
            };
        }

        // Generic GetResult methods (backward compatibility)
        public static ResponseResult<TResult> GetResult(ResultCodeStatus code, TResult data, object? testSchema, string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(code, message),
                Data = data,
                TestSchema = testSchema
            };
        }

        public static ResponseResult<TResult> GetResult(ResultCodeStatus code, TResult data, string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(code, message),
                Data = data
            };
        }

        public static ResponseResult<TResult> GetResult(ResultCodeStatus code, string message = "")
        {
            return new ResponseResult<TResult>()
            {
                Result = new ResultCode(code, message)
            };
        }

        // Utility methods
        public bool IsSuccess()
        {
            return Result?.Code == ResultCodeStatus.Success ||
                   Result?.Code == ResultCodeStatus.Created;
        }

        public bool IsError()
        {
            return !IsSuccess();
        }

        public int GetStatusCode()
        {
            return (int)(Result?.Code ?? ResultCodeStatus.InternalServerError);
        }
    }
}
