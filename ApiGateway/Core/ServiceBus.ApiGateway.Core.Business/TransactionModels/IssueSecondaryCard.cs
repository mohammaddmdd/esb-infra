using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
   public class IssueSecondaryCard : TransactionObject
    {
        public bool IsSuccess { get; set; }
        public string Id { get; set; }//
        public string Message { get; set; }
        public string TransactionId { get; set; }//
        public string PersianName { get; set; }
        public string EnglishName { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string CustomerNumber { get; set; }
        public string NationalId { get; set; }
        public string CardNumber { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string CardGroupName { get; set; }
        public string DocNumbers { get; set; }
        public string Crmno { get; set; }
        public string  MaknaCode { get; set; }
        public string DepositNumber { get; set; }

    }
}
