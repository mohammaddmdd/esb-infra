namespace Mediator.Dgt.Esb.Ach.AddContractSettlement.Models
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }
}