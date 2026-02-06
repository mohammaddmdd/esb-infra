using Mediator.In.ModernBanking.InquiryAttorneryDeposit.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.InquiryAttorneryDeposit.Helpers
{
    public class ValidationHelper
    {
        public static void ValidateMandatoryInput(InputRequestModel inputRequest)
        {
            if (string.IsNullOrEmpty(inputRequest.NationalCode) && string.IsNullOrEmpty(inputRequest.Iban) &&
                string.IsNullOrEmpty(inputRequest.DepositNumber))
            {
                var errorList = new List<ErrorItem> {
                    new ErrorItem() {Code = 3064 , ParamName = "NationalCode", ParamPath = "NationalCode" },
                    new ErrorItem() {Code = 3064 , ParamName = "DepositNumber", ParamPath = "DepositNumber" },
                    new ErrorItem() {Code = 3064 , ParamName = "Iban", ParamPath = "Iban" }

                };
                throw new MediatorException("validationFalied", 1038, errorList);
            }

        }
        //public static void ValidateToken(DispatcherMessage dispatcherMessage)
        //{
        //    if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
        //        throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
        //    else
        //        dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };

        //}
    }
}
