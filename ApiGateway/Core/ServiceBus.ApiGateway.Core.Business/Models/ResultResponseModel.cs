using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ErrorItems
    {
        public string Desc { get; set; }
        public int Code { get; set; }
        public string ParamName { get; set; }
        private string _paramPath;
        public string ParamPath
        {
            get => string.IsNullOrWhiteSpace(_paramPath) ? ParamName : _paramPath;
            set => _paramPath = value;
        }
    }

    public class ErrorItemsWithValue : ErrorItems
    {
        public List<object> Values { get; set; }
    }

    public sealed class ResultResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItems> ErrorList { get; set; }

    }
}
