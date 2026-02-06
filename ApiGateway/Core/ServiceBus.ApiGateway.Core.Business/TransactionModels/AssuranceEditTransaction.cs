using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public class AssuranceEditTransaction: TransactionObject
    {
        public string TransactionId { get; set; }       
        public long DifferenceInsuranceAmount { get; set; }               
        public string InsuranceDate { get; set; }
        public string InsuranceDeadLine { get; set; }               
        public string InsuranceNumber { get; set; }
        public string InsuranceCompany { get; set; }
        public string Serial { get; set; }
        public string CustomerAccount { get; set; }
        public string CustomerComment { get; set; }
        public long InsurerShare { get; set; }
        public string InsurerAccount { get; set; }
        public string InsurerComment { get; set; }
        public string BankShare { get; set; }
        public string BankAccount { get; set; }
        public string BankComment { get; set; }
        public string TransactionCode { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
