using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Infra.Fraud.SelfCallFinalizer
{
    public class PayaReq
    {
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionBillNumber { get; set; }
        public string SourceDepNum { get; set; }
        public string DestBankCode { get; set; }
        public long Amount { get; set; }
        public string TransactionChannelType { get; set; }
        public string DetailType { get; set; }
        public string NationalCode { get; set; }
        public string CustomerNumber { get; set; }
        public string ShahabCode { get; set; }
        public string SentToCentralBankIban { get; set; }
        public string IsFromBox { get; set; }
    }

    public class SatnaReq
    {
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionBillNumber { get; set; }
        public string SourceDepNum { get; set; }
        public string DestBankCode { get; set; }
        public long Amount { get; set; }
        public string DetailType { get; set; }
        public string SenderNationalCode { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string SenderShahabCode { get; set; }
        public string SentToCentralBankIban { get; set; }
        public string IsFromBox { get; set; }
        public string Currency { get; set; }
    }

    public class SpecialIssueDoc
    {
        public string TransactionID { get; set; }
        public string PersonnelCode { get; set; }
        public string TransferBillNumber { get; set; }
        public string TransactionChannel { get; set; }
        public string TerminalCode { get; set; }

        public List<DocumentItem> DocumentItem { get; set; }
    }

    public class DocumentItem
    {
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string IsoCode { get; set; }
        public string GateType { get; set; }
        public string SequenceCounter { get; set; }
        public string RRN { get; set; }
        public string AcquireBankId { get; set; }
        public string ItemSOC { get; set; }

    }

    public class IssueDoc
    {
        public string TransactionID { get; set; }
        public string PersonnelCode { get; set; }
        public string TransferBillNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long SourceAmount { get; set; }
        public string SourceAccount { get; set; }
    }

    public class Fraud
    {
        public Fraud(string businessIdInput)
        {
            businessId = businessIdInput;
        }

        public string TransactionDatetime { get; set; } = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        public string businessId { get; set; } = "PASARGAD";
        public string sysName { get; set; } = "ESB";
        public bool FailOrReverse { get; set; } = false;
        public string TransactionDate { get; set; }
        public string TRANSACTIONID { get; set; }
        public string UserId { get; set; }
        public string TransactionBillNumber { get; set; }
        public string srcAccountNumber { get; set; }
        public string destAccountNumber { get; set; }
        public string srcIBan { get; set; }
        public string destIBan { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long TRANSACTIONAMOUNT { get; set; }
        public int IsDebtor { get; set; }
        public string TransactionChannel { get; set; }
        public string TerminalCode { get; set; }
        public string ItemSOC { get; set; }
        public string IsoCode { get; set; }
        public string GateType { get; set; }
        public string SequenceCounter { get; set; }
        public string RefrenceNumber { get; set; }
        public string AcquireBankId { get; set; }
        public string DetailType { get; set; }
        public string ShahabCode { get; set; }
        public string SentToCentralBankIban { get; set; }
        public string IsFromBox { get; set; }
        public string CurrencyId { get; set; }
        public List<string> SrcCustomerNumber { get; set; }
        public List<string> DestCustomerNumber { get; set; }
        public List<string> SrcNationalCode { get; set; }
        public List<string> DestNationalCode { get; set; }

        /// <summary>
        /// just for GetOwnerAndSignerDeposit api
        /// </summary>
        public List<string> DepositNumberOrIBAN { get; set; }
        public int TRANSACTIONTYPE { get; set; }
        public string TRANSACTIONTYPENAME { get; set; }
        public List<string> SourceIBans { get; set; }
        public List<string> SourceDeposits { get; set; }
        public List<string> DestIBans { get; set; }
        public List<string> DestDeposits { get; set; }
    }

    public class Response
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<InnerResponse> ResultData { get; set; }
    }

    public class InnerResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
    }
}
