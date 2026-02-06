using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Insurance.InquirySalesTransaction.Models
{
   
    public class ResultDataModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionDate { get; set; }
        public string Result { get; set; }

        public async static Task<ResultDataModel> Set(ResponseModel responseModel, IRequestManager requestManager)
        {
            if (responseModel == null) return null;
            var message =await GetEsbRsCode(requestManager, responseModel.State);
            return new ResultDataModel
            {
                RsCode = message.RsCode,
                Message =  message.FaMessage,
                IsSuccess = message.RsCode == 1,
                TransactionDate = responseModel.TransactionDate,
                Result = responseModel.ResponseBody?.Replace("\"", "'")
            };
        }

        private static async Task<Message> GetEsbRsCode(IRequestManager requestManager, TransactionState state)
        {
            switch (state)
            {
                case TransactionState.InProgress:
                    return await requestManager.GetResultMessageByRsCode(4127);
                case TransactionState.Success:
                    return await requestManager.GetResultMessageByRsCode(1);
                case TransactionState.Failed:
                    return await requestManager.GetResultMessageByRsCode(0);
                case TransactionState.Reversing:
                    return await requestManager.GetResultMessageByRsCode(2593);
                case TransactionState.Reversed:
                    return await requestManager.GetResultMessageByRsCode(1977);
                default:
                    return await requestManager.GetResultMessageByRsCode(0);
            }

        }
    }
}


