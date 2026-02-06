using Mediator.Pichak.CashingInquiry;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Helpers;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public static async Task<SuccessResultData> CreateSuccessed(IRequestManager requestManager)
        {
            return new SuccessResultData
            {
                ConflictList = null,
                ResultCashing = true
            };
        }
        public static async Task<SuccessResultData> CreateFailedHasConfilict(IRequestManager requestManager)
        {
            List<string> errorCodes = new List<string>
            {
                "CC100","CC102","CC103","CC104","CC106","CC107"
            };
            List<Conflict> conflicts = new List<Conflict>();
            foreach (string code in errorCodes)
            {
                conflicts.Add(await MapErrorToEsb(code, requestManager));
            }
            return new SuccessResultData
            {
                ConflictList = conflicts,
                ResultCashing = false
            };
        }
        public static async Task<FailedResultData> CreateFailed(string traceId)
        {
            return new FailedResultData
            {
                RequestTraceId = traceId,
               
            };
        }

        public static async Task<Conflict> MapErrorToEsb(string errorCode, IRequestManager requestManager)
        {
            var message = await requestManager.GetThirdPartyResultMessages("Pichak", errorCode);
            return new Conflict
            {
                ErrorCode = message.RsCode.ToString(),
                ErrorMessage = message.FaMessage
            };
        }
    }
}
