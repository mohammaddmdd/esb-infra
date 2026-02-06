using System.Collections.Generic;
using Mediator.Shaparak.GetCardInformation.End.Models.SubModels;

namespace Mediator.Shaparak.GetCardInformation.End.Models
{
    public class RedisDataResponse
    {
        public bool IsSuccess { get; set; }

        public List<TransferCardTransactionResponse> ResultData { get; set; }

        public static RedisDataResponse Create(TransferCardTransactionResponse cachedCardInformation, Response response, DateTime cardInfoTrxDate)
        {
            if (cachedCardInformation is null ||response is null) return null;

            return new RedisDataResponse
            {
                IsSuccess = true,
                ResultData = TransferCardTransactionResponse.Set(cachedCardInformation, response, cardInfoTrxDate)
            };
        }
    }
}
