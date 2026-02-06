namespace Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models.SubModels
{
    public interface IResultData { }
    public class MainResultData : IResultData
    {
        public string Result { get; set; }
        public string Guid { get; set; }
        public static MainResultData Create()
        {
            return new MainResultData { Result = null, Guid = null };
        }
    }
    public class ResultData : MainResultData, IResultData
    {
        public long? RegionIndex { get; set; }
        public long? BranchIndex { get; set; }        
        public long? Amount { get; set; }
        public string PaymentId { get; set; }
        public string Period { get; set; }
        public long? OrganizationType { get; set; }
        public string CompanyName { get; set; }
        public long? TerminalType { get; set; }
        public string BillId { get; set; }        
        public string PAN { get; set; }
        public string FileNumber { get; set; }
        public long? CompanyCode { get; set; }
        public long? ReferenceNo { get; set; }
        public long? TraceNo { get; set; }
        public string CompanyNameEn { get; set; }
        public string ReceivedDt { get; set; }
        public string TerminalId { get; set; }
        public string RequestDate { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Amount = response.Amount,
                PaymentId = response.PaymentId,
                Period = response.Period,
                OrganizationType = response.OrganizationType,
                CompanyNameEn = response.CompanyNameEn,
                TerminalType = response.TerminalType,
                BillId = response.BillId,                
                PAN = response.PAN,
                FileNumber = response.FileNumber,
                CompanyCode = response.CompanyCode,
                ReferenceNo = response.ReferenceNo,
                BranchIndex = response.BranchIndex,
                TraceNo = response.TraceNo,                
                CompanyName = response.CompanyName,
                Guid = response.Guid,
                ReceivedDt = response.ReceivedDt,
                TerminalId = response.TerminalId,
                RequestDate = response.RequestDate,
                RegionIndex = response.RegionIndex,
                Result = response.Result
            };
        }

    }
}
