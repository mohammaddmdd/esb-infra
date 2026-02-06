
namespace Mediator.Shaparak.TransferCardToCard.Start.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }

        public static Result Create(bool isSuccess, int rsCode, string message)
        {
            return new Result
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message
            };
        }
    }
}
