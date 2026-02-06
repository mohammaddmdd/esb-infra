using Mediator.In.Cms.CardAccountPaymentsList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;


namespace Mediator.In.Cms.CardAccountPaymentsList.Helpers
{
    public class Validator
    {
        public static void InputValidation(InputRequest inputRequestModel)
        {
            if (inputRequestModel.CardPAN == "" && inputRequestModel.FileNumber == null)
            {
                throw new MediatorException("Invalid input", 1038,
                    new List<ErrorItem>
                    {
                        new ErrorItem { Code = 1038, Desc = "", ParamName = "FileNumber" },
                        new ErrorItem { Code = 3064, Desc = "", ParamName = "CardPAN" }
                    });
            }
            else if (inputRequestModel.CardPAN == null && inputRequestModel.FileNumber == null)
            {
                throw new MediatorException("Invalid input", 1038,
                    new List<ErrorItem>
                    {
                        new ErrorItem { Code = 1038, Desc = "", ParamName = "FileNumber" },
                        new ErrorItem { Code = 1038, Desc = "", ParamName = "CardPAN" }
                    });
            }
        }
    }
}
