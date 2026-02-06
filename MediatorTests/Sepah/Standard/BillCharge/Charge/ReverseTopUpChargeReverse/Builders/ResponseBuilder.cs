using Mediator.Charging.TopUpChargeReverse;
using MediatorTests.Shared;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ReverseTopUpChargeReverse.Builders
{
    internal class ResponseBuilder
    {
        private const string TerminalType = "1";
        private const string BcpSuccessRsCode = "0";
        private const string BcpUnsuccessRsCode = "1";
        private const string SomeBcpUnsuccessMessage = "اشکال در پردازش تراکنش";

        internal string BuildSuccessBcpResponse()
        {
            return new BcpResponse
            {
                TerminalType = TerminalType,
                PAN = ValidTestData.DepositNumber,
                ReferenceNo = ValidTestData.ReferenceNumber,
                Amount = ValidTestData.Amount,
                TraceNo = ValidTestData.traceNumber,
                ReceivedDt = ValidTestData.AShamsiDate,
                Guid = ReverseTopUpChargeReverseSharedData.Guid,
                RsCode = BcpSuccessRsCode
            }.ToJson();
        }

        internal string BuildUnSuccessBcpResponse()
        {
            return new BcpResponse
            {
                TerminalType = TerminalType,
                PAN = ValidTestData.DepositNumber,
                ReferenceNo = ValidTestData.ReferenceNumber,
                Amount = ValidTestData.Amount,
                TraceNo = ValidTestData.traceNumber,
                ReceivedDt = ValidTestData.AShamsiDate,
                Guid = ReverseTopUpChargeReverseSharedData.Guid,
                RsCode = BcpUnsuccessRsCode,
                Error = SomeBcpUnsuccessMessage
            }.ToJson();
        }

        internal EsbStandardSuccessResponse<ResponseModel> BuildSuccessResponseModel()
        {
            return new EsbStandardSuccessResponse<ResponseModel>
            {
                IsSuccess = true,
                RsCode = ValidTestData.EsbSuccessRsCode,
                Message = ValidTestData.EsbSuccessFaMessage,
                ResultData = new ResponseModel
                {
                    TerminalType = TerminalType,
                    PAN = ValidTestData.DepositNumber,
                    ReferenceNo = ValidTestData.ReferenceNumber,
                    Amount = ValidTestData.Amount,
                    TraceNo = ValidTestData.traceNumber,
                    ReceivedDt = ValidTestData.AShamsiDate
                }
            };
        }

        internal EsbStandardUnsuccessResponse BuildUnSuccessResponseModel()
        {
            return new EsbStandardUnsuccessResponse
            {
                IsSuccess = false,
                RsCode = ValidTestData.EsbGeneralUnSuccessRsCode,
                Message = SomeBcpUnsuccessMessage
            };
        }
    }
}
