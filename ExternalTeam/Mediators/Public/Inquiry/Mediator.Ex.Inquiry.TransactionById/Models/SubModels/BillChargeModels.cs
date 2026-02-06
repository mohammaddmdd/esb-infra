namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class BillCharge
    {
        public bool IsSuccess { get; set; }
        public string ReceivedDt { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string TerminalId { get; set; }
        public string Guid { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string PAN { get; set; }
        public string OrganizationType { get; set; }
        public string TerminalType { get; set; }
        public string Period { get; set; }
        public string FileNumber { get; set; }
        public string Amount { get; set; }        

        public static BillCharge Set(BillChargeResponse response)
        {
            if (response is null) return null;

            return new BillCharge
            {
                IsSuccess = response.IsSuccess,
                Guid = response.Guid,                
                TerminalId = response.TerminalId,
                ReceivedDt = response.ReceivedDt,
                TraceNo = response.TraceNo,
                ReferenceNo = response.ReferenceNo,
                BillId = response.BillId,
                FileNumber = response.FileNumber,
                OrganizationType = response.OrganizationType,
                PAN = response.PAN,
                PaymentId = response.PaymentId,
                Period = response.Period,
                TerminalType = response.TerminalType,
                Amount = response.BillChargeAmount                
            };
        }
    }
}
