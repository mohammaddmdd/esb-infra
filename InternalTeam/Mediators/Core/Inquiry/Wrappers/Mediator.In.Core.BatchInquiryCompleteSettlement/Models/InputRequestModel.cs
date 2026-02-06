namespace Mediator.In.Core.BatchInquiryCompleteSettlement.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public List<string> PodTransactionIdList { get; set; }
    }
}
