
namespace Mediator.Siagh.CalculateResult.Models
{
    public class Result
    {
        public int ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public static Result Create(int errorCode, string errorMessage)
        {
            return new Result { ErrorCode = errorCode, ErrorMessage = errorMessage };
        }
    }
}
