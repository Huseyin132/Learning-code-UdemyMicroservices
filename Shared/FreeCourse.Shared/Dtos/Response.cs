using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace FreeCourse.Shared.Dtos
{
    public class Response<T>
    {
        public T Data { get;private set; }

        [JsonIgnore]
        public int StatuseCode { get; private set; }
        
        [JsonIgnore]
        public bool IsSuccesful { get; private set; }

        public List<string> Errors { get; set; }

        public static Response<T> Success(T data,int statusCode) 
        {
            return new Response<T> { Data = data, StatuseCode = statusCode,IsSuccesful=true };
        }
        public static Response<T> Success( int statusCode)
        {
            return new Response<T> { Data =default(T), StatuseCode = statusCode, IsSuccesful = true };
        }
        public static Response<T> Fail(List<string> errors ,int statusCode)
        {
            return new Response<T> { Errors=errors, StatuseCode = statusCode, IsSuccesful = false };
        }
        public static Response<T> Fail(string error, int statusCode)
        {
            return new Response<T> { Errors =new List<string> { error }, StatuseCode = statusCode, IsSuccesful = false };
        }
    }
}
