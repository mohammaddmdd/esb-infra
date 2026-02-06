
namespace Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models.SubModels
{
    public class InquiryResult
    {
        public string ReferenceId { get; set; }
        public string UId { get; set; }
        public string FiscalId { get; set; }
        public string Status { get; set; }
        public object Data { get; set; }
        public string PacketType { get; set; }

        public static InquiryResult Create(Response response)
        {
            if (response is null)
                return null;

            return new InquiryResult
            {
                Data = response.Data,
                PacketType = response.PacketType,
                FiscalId = response.FiscalId,
                Status = response.Status,
                ReferenceId = response.ReferenceNumber,
                UId = response.Uid
            };
        }
    }
}
