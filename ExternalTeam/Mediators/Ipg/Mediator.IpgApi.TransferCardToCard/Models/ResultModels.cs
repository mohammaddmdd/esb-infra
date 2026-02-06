namespace Mediator.IpgApi.TransferCardToCard.Models
{
    internal class Result
    {
        public string TransDate { get; set; }
        public int RsCode { get; set; }
        public long? RefNumber { get; set; }
        public int? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TrackingNumber { get; set; }
        public string Amount { get; set; }
        public static Result Create(Response response)
        {
            if (response is null) return null;
            return new Result
            {
                Amount = response.Amount,
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RefNumber = response.RefNumber,
                SeqNumber = response.SeqNumber,
                RsCode = response.RsCode,
                TrackingNumber = response.TrackingNumber,
                TransDate = response.TransDate,
            };
        }
    }
}
