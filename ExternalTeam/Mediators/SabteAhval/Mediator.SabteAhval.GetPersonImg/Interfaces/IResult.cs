
namespace Mediator.SabteAhval.GetPersonImg.Interfaces
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
}
