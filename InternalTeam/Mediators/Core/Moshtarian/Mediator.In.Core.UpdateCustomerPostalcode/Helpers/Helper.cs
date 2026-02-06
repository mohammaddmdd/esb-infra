using Mediator.In.Core.UpdateCustomerPostalcode.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.UpdateCustomerPostalcode.Helpers
{
    public static class Helper
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();

            if (string.IsNullOrEmpty(inputRequestModel.PostalCode))
            {
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "PostalCode", ParamPath = "PostalCode" });
            }
            else if (inputRequestModel.PostalCode.Any(c => !char.IsDigit(c)))
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "PostalCode", ParamPath = "PostalCode" });
            }

            if (string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "NationalCode", ParamPath = "NationalCode" });
            }
            else if (inputRequestModel.NationalCode.Any(c => !char.IsDigit(c)))
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "NationalCode", ParamPath = "NationalCode" });
            }

            if (errorItems.Count != 0)
            {
                throw new MediatorException("Invalid input request", 1038, errorItems);
            }
        }
    }
}
