using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Proxy.SabteAsnad.GetLatestInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models
{
    public class InputRequest
    {
        [Description("شناسه ملی")]
        public string NationalCode { get; set; }

        [Description("نام")]
        public string Name { get; set; }

        public void Validate(DispatcherMessage dispatcherMessage)
        {
            if (string.IsNullOrWhiteSpace(NationalCode) && string.IsNullOrWhiteSpace(Name))
            {
                var errorList = new List<ErrorItem>
                {
                    new ErrorItemWithValue { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(NationalCode), ParamPath = nameof(NationalCode), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(Name), ParamPath = nameof(Name), Values = null }
                };

                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
            }

            if (string.IsNullOrWhiteSpace(NationalCode) && !string.IsNullOrWhiteSpace(Name))
                dispatcherMessage.EndPointResponse = Result.Set().ToSafeJson();
        }
    }
}
