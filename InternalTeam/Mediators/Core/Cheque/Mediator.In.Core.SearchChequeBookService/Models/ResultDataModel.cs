using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchChequeBookService.Models
{
    public class ResultData
    {
        public string RequestCode { get; set; }
        public string IssuerBranchCode { get; set; }
        public string NumOfCheques { get; set; }
        public string IssueDate { get; set; }
        public string ChequeBookType { get; set; }
        public string FirstChequeNumber { get; set; }
        public string LastChequeNumber { get; set; }
        public string Cashed { get; set; }
        public string PartialCashed { get; set; }
        public string Bounced { get; set; }
        public string Deposited { get; set; }
        public string Blocked { get; set; }
        public string Cancelled { get; set; }
        public string Issued { get; set; }
        public string Entered { get; set; }
        public string Usable { get; set; }
        public string Resolved { get; set; }
        public string NoAction { get; set; }
    }

    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Set(List<ChequeBookSearchReturnVO> chequeBookSearchReturn)
        {
            return new ResultDataModel
            {
                Result = chequeBookSearchReturn.Select(item => new ResultData
                {
                    RequestCode = item.RequestCode,
                    IssuerBranchCode = item.IssuerBranchCode,
                    NumOfCheques = item.NumOfCheques,
                    IssueDate = item.IssueDate,
                    ChequeBookType = item.ChequeBookType,
                    FirstChequeNumber = item.FirstChequeNumber,
                    LastChequeNumber = item.LastChequeNumber,
                    Cashed = item.Cashed,
                    PartialCashed = item.PartialCashed,
                    Bounced = item.Bounced,
                    Deposited = item.Deposited,
                    Blocked = item.Blocked,
                    Cancelled = item.Cancelled,
                    Issued = item.Issued,
                    Entered = item.Entered,
                    Usable = item.Usable,
                    Resolved = item.Resolved,
                    NoAction = item.NoAction
                }).ToList()
            };
        }
    }
}