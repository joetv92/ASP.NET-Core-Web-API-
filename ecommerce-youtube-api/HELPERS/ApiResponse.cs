using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HELPERS
{
    public class ApiResponse<T>
    { 
        public string Message { get; set; }
        public T Data { get; set; }
        public int StatusCode { get; set; }

        public ApiResponse(T data, string message = null, int statusCode = 200)
        { 
            Message = message;
            Data = data;
            StatusCode = statusCode;
        }
    }

    public class ApiResponse
    { 
        public string Message { get; set; }
        public int StatusCode { get; set; }

        public ApiResponse(string message = null, int statusCode = 200)
        { 
            Message = message;
            StatusCode = statusCode;
        }
    }
}
