using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.Report
{
    public class BillStatusPursuitFilter
    {
        public string PaymentId { get; set; }
        public string BillId { get; set; }
    }

    public class BillStatusPursuitReportModel
    {
        public string BillID { get; set; }
        public string PayID { get; set; }
        public string DocumentId { get; set; }
        public string Period { get; set; }
        public decimal Amount { get; set; }
        public string CardNumber { get; set; }
        public string AccountNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string SeqCounter { get; set; }
        public string TransactionDate { get; set; }
        public string PaymentBy { get; set; }
        public bool IsSuccess { get; set; }
        #region Ctors
        public BillStatusPursuitReportModel()
        {
        }

        public BillStatusPursuitReportModel(bool mock)
        {
            if (mock)
            {
                Amount = 1000;
                BillID = "7731117609154";
                IsSuccess = true;// is it needed
                PayID = "41318352";
                ReferenceNumber = "1321111095457";
                this.DocumentId = "12132545";
                TransactionDate = new DateTime(2018, 1, 1, 16, 13, 9).ToLongDateString();
                Period = "1";
                PaymentBy = "1"; //ModernTerminal
                SeqCounter = "1111123123";
                CardNumber = "5022 **** **** 123123";
            }
        }

        #endregion
    }

    public class InquiryResponse
    {
        public string Guid { get; set; }
        public string Amount { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string Period { get; set; }
        public string OrganizationType { get; set; }
        public string FileNumber { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public string Error { get; set; }
        public string PAN { get; set; }
        public string ReferenceNo { get; set; }
        public string TraceNo { get; set; }
        public string TerminalType { get; set; }
        public string ReceivedDt { get; set; }
    }

}
