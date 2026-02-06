using Mediator.In.Hamyari.CreateLegalCustomer.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Hamyari.CreateLegalCustomer.Common
{
    public static class Helper
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            var errorList = new List<ErrorItem>();
            if (inputRequestModel.Address == null)
            {
                errorList.Add(new ErrorItem { Code = 3064, Desc = "", ParamName = "Address" });
            }

            if (inputRequestModel.LegalCustomerRelations == null || !inputRequestModel.LegalCustomerRelations.Any())
            {
                errorList.Add(new ErrorItem { Code = 3064, Desc = "", ParamName = "LegalCustomerRelations" });
            }
           
            if (errorList.Any())
                throw new MediatorException("Invalid input", 1038, errorList);
        }
      
    }
}
