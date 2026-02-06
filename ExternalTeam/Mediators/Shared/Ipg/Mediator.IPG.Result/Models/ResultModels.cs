using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.IPG.Result.Models
{
    public class BaseResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string TransDate { get; set; }        
        public long? RefNumber { get; set; }
        public long? SeqNumber { get; set; }           
    }

    public class CardInfoResult : BaseResult
    {
        public string ResultData { get; set; }

        public List<string> ExtraData { get; set; }

        public static CardInfoResult Create(CardInfoResponse response)
        {
            if (response is null)
                return null;

            return new CardInfoResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = response.ResultData?.Name,
                RefNumber = response.ResultData?.RefNumber ?? 0,
                SeqNumber = response.ResultData?.SeqNumber ?? 0,
                TransDate = !string.IsNullOrWhiteSpace(response.ResultData?.TransDate) ? response.ResultData?.TransDate : null,
                ExtraData = null
            };
        }
    }

    public class TransferResult : BaseResult
    {
        public string Amount { get; set; }
        public string TrackingNumber { get; set; }
        public static TransferResult Create(TransferResponse response)
        {
            if (response is null)
                return null;

            return new TransferResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                RefNumber = response.ResultData?.RefNumber ?? 0,
                SeqNumber = response.ResultData?.SeqNumber.ToSafeInt(),
                TransDate = !string.IsNullOrWhiteSpace(response.ResultData?.TransDate) ? response.ResultData?.TransDate : null,
                TrackingNumber = null,
                Amount = null,
            };
        }
    }
    
    public class CardAuthenticateResult : BaseResult
    {
        public static CardAuthenticateResult Create(CardAuthenticateResponse response)
        {
            if (response is null)
                return null;

            return new CardAuthenticateResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,                
                RefNumber = response.ResultData?.RefNumber ?? null,
                SeqNumber = response.ResultData?.SeqNumber ?? null,
                TransDate = !string.IsNullOrWhiteSpace(response.ResultData?.TransDate) ? response.ResultData.TransDate : null,               
            };
        }
    }
}
