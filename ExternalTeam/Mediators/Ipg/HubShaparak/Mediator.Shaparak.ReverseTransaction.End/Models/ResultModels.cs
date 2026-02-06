namespace Mediator.Shaparak.ReverseTransaction.End.Models;

public class Result
{
    public bool IsSuccess { get; set; }

    public int RsCode { get; set; }

    public string Message { get; set; }

    public static Result Create(int rscode, string message, bool isSuccess)
    {
        return new Result
        {
            IsSuccess = isSuccess,
            RsCode = rscode,
            Message= message
        };
    }
}