using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class ChequeWithrawTransaction: BaseTransactionModel
    {
   
        public string Seri { get; set; }        
        public string Serial { get; set; }        
        public string SayadNumber { get; set; }        
        public string Date { get; set; }        
        public ulong Amount { get; set; }        
        public string CarrierName { get; set; }        
        public string CarrierLastName { get; set; }        
        public string CarrierPostalCode { get; set; }       
        public string CurrencySwiftCode { get; set; } 
        public string CarrierNationalCode { get; set; }        
        public string CreditorDepositNumber { get; set; }        
        public string CommittedDepositNumber { get; set; }        
        public string CarrierNationalityIsoCode { get; set; }        
        public string DocumentComment { get; set; }        
        public string TypeOfCreditorCustomer { get; set; }        
        public string CreditorNationalCode { get; set; }        
        public string CreditorMobileNumber { get; set; }        
        public string CreditorPostalCode { get; set; }        
        public string CarrierAddress { get; set; }        
        public string CarrierMobileNumber { get; set; }
        public string TransactionCode { get; set; }
        public string ErrorCode { get; set; }
    }
}
