namespace Mediator.Dgt.Esb.Ach.ChangeContractSettlementEnability.Models
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }
}