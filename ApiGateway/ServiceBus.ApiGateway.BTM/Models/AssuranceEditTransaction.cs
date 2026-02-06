using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class AssuranceEditTransaction: BaseTransactionModel
    {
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
        public string ErrorCode { get; set; }
    }
}
