using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;

namespace Mediator.In.CCA.GrantPermitLoanAndCommitments.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new InputRequestModel()
            {
                CustomerNumbers = inputRequestModel.CustomerNumbers,
                FileNumber = inputRequestModel.FileNumber,
                Amount = inputRequestModel.Amount,
                CurrencyId = inputRequestModel.CurrencyId,
                RequestType = inputRequestModel.RequestType,
                RequestState = inputRequestModel.RequestState,
                BranchCode = inputRequestModel.BranchCode
            }.ToJson().ConvertToBytes();
        }
    }
}