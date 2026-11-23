// 文件路径：/Models/Common/Result.cs
using System;

namespace ExamDemo.Models.Common
{
    /// <summary>无数据的统一返回结构</summary>
    public class Result
    {
        /// <summary>业务状态码：200成功，400参数错误，401未登录，403无权限，500系统异常</summary>
        public int Code { get; set; }
        /// <summary>提示信息</summary>
        public string Message { get; set; }

        public static Result Ok(string message = "操作成功")
        {
            return new Result { Code = 200, Message = message };
        }

        public static Result Fail(int code, string message)
        {
            return new Result { Code = code, Message = message };
        }
    }

    /// <summary>带数据的统一返回结构</summary>
    public class Result<T>
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public static Result<T> Ok(T data, string message = "操作成功")
        {
            return new Result<T> { Code = 200, Message = message, Data = data };
        }

        public static Result<T> Fail(int code, string message, T data = default(T))
        {
            return new Result<T> { Code = code, Message = message, Data = data };
        }
    }
}