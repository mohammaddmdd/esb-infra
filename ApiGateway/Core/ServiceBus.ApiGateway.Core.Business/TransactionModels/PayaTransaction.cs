using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class PayaTransaction : TransactionObject
    {
        public Boolean IsSuccess { get; set; }
        public string Id { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string EndToEndId { get; set; }
        public string CustomerNumber { get; set; }
        public string DestinationIBAN { get; set; }
        public string NationalCode { get; set; }
        public string Amount { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DepositIBAN { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string SpecialNumber { get; set; }
        public string FullName { get; set; }
        public string AccountType { get; set; }
        public string DestAccount { get; set; }
        public string ErrorCode { get; set; }
        public string ShaparakTrackingNumber { get; set; } = "";
        public string ShaparakReferenceNumber { get; set; } = "";
        public string Message { get; set; }
        public string Error { get; set; }
        public bool IsAutoVerify { get; set; }
        public bool IsDirectVerify { get; set; }
        public DateTime? ActivationDateTime { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public string Branch { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public bool? IsNewPaya { get; set; }
        public string PayaType { get; set; }
        public string PersonnelCode { get; set; }
        public string UserName { get; set; }
    }
}
