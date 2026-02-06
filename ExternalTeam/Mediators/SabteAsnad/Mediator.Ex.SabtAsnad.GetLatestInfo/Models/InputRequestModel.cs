using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo.Models
{
    public class InputRequest
    {
        [Description("شناسه ملی")]
        public string NationalCode { get; set; }

        [Description("نام")]
        public string Name { get; set; }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(NationalCode) && string.IsNullOrWhiteSpace(Name))
            {
                var errorList = new List<ErrorItem>
                {
                    new ErrorItemWithValue { Code = 4027, ParamName = "NationalCode", ParamPath = "NationalCode", Values = null },
                    new ErrorItemWithValue { Code = 4027, ParamName = "Name", ParamPath = "Name", Values = null }
                };
                throw new MediatorException("InvalidInput", 1038, errorList);
            }
        }
    }
}
