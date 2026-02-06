using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CCA.ScoringByApiServices.Models
{
    public class OutputRequestModel
    {
        public static byte[] CreateRequest(InputRequestModel inputRequestModel)
        {
                   return new 
                    {
                       ProcessBusinessId = inputRequestModel.ProcessBusinessId,
                       IsMustCreateNew = inputRequestModel.IsMustCreateNew,
                       ValidityPeriodHours = inputRequestModel.ValidityPeriodHours,
                       RequestId = inputRequestModel.RequestId,
                       CalculateParameters = inputRequestModel.CalculateParameters,
                       SearchParameters = inputRequestModel.SearchParameters,
                       ApiServicesToBeCalled = inputRequestModel.ApiServicesToBeCalled,
                       IsMustOverride = inputRequestModel.IsMustOverride
                   }.ToSafeJson().ConvertToBytes();
        }
    }
}
