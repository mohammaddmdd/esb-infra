using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Shared.Models
{
    public class EsbStandardResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
    public class EsbStandardResponseErrorItemWithValue
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }
    }
    public class EsbStandardSuccessResponse<T> : EsbStandardResponse
    {
        public T ResultData { get; set; }
    }

    public class EsbStandardUnsuccessResponse : EsbStandardResponse
    {

    }

    public class EsbStandardUnsuccessResponseWithValue
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }
    }
}