using Mediator.In.Core.CloseCurrentSavingDeposits.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.CloseCurrentSavingDeposits.Models
{

    public class ResultData
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string DepositCloseStatus { get; set; }
        public string DepositCloseStatusMessage { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }

    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public async static Task<ResultDataModel> Create(IRequestManager requestManager, ResponseModel responseModel)
        {
            if (responseModel?.CloseCurrentSavingDepositsVOList == null || !responseModel.CloseCurrentSavingDepositsVOList.Any())
                return null;

            var resultData = new ResultDataModel { Result = new List<ResultData>() };
            foreach (var item in responseModel.CloseCurrentSavingDepositsVOList)
            {
                var message = await GetEsbRsCode(requestManager, item.RsCode);

                resultData.Result.Add(new ResultData
                {
                    DepositNumber = item.DepositNumber,
                    DepositCloseStatus = item.DepositCloseStatus,
                    DepositCloseStatusMessage = item.DepositCloseStatusMessage,
                    Iban = item.Iban,
                    Message =string.IsNullOrEmpty(item.ErrorMessage)? message.FaMessage: item.ErrorMessage,
                    RsCode = message.RsCode
                });
            }
            return resultData;
        }

        private static async Task<Message> GetEsbRsCode(IRequestManager requestManager, string CoreRsCode)
        {
            return await requestManager.GetThirdPartyResultMessages(Consts.SourceName, CoreRsCode);
        }
    }
}


