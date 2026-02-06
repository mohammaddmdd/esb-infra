using System.Collections.Generic;

namespace Mediator.Merat.MeratFileInquiry
{
    class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    class ResultData
    {
        public MeratFileInformation MeratFileInformation { get; set; }
        public FacilityInformation FacilityInformation { get; set; }
        public List<ChequeInformation> ChequeInformationList { get; set; }
        public string Date { get; set; }
    }
    class MeratFileInformation
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public long DebitCelling { get; set; }
        public string NationalId { get; set; }
        public string CommitmentCelling { get; set; }
        public string FileNumber { get; set; }
        public string ExpireDate { get; set; }
        public long RemainDebitCelling { get; set; }
        public long RepyMonthlyInstallment { get; set; }

    }
    class FacilityInformation
    {
        public long TotalRemainedSarResid { get; set; }
        public long TotalRemainedMoavagh { get; set; }
        public long TotalRemainedMashkuk { get; set; }
    }
    class ChequeInformation
    {
        public string ChequeId { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string BankBranch { get; set; }
        public string AccountNumber { get; set; }
        public string ChequeNumber { get; set; }
        public long AmountCheque { get; set; }
        public string DateCheque { get; set; }
        public string DateBackCheque { get; set; }
    }
}
