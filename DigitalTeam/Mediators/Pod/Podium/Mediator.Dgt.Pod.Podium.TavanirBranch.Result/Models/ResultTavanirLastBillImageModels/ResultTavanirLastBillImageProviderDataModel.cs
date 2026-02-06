namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirLastBillImageModels
{
    public class ResultTavanirLastBillImageProviderData
    {
        public long? BillIdentifier { get; set; }

        public long? PaymentIdentifier { get; set; }

        public string Extension { get; set; }

        public string PaymentDeadLine { get; set; }

        public string Document { get; set; } //base64

        public string CompanyName { get; set; }
    }
}
