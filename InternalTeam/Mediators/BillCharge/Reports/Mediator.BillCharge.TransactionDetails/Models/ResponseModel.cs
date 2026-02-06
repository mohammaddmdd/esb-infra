
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BillCharge.TransactionDetails.Models
{
    public class ResponseModel
    {
        public string Result { get; set; }
        public string Guid { get; set; }
        public int? RsCode { get; set; }
        public string Error { get; set; }
        public string OrigRSCode { get; set; }
        public string ReverseState { get; set; }
        public string SAN { get; set; }
        public string CardPan { get; set; }
        public string TransactionState { get; set; }
        public string TerminalType { get; set; }
        public string OrigGuid { get; set; }
        public string Amount { get; set; }
        public string ReceivedDt { get; set; }
        public string RRN { get; set; }
        //1
       // public string PaymentId { get; set; }
        //1
     //  public string BillId { get; set; }
        //1 //3
        public string FeeAmount { get; set; }
        //2 
        //List<object>
     //   public string ProductItems { get; set; }
        //3
     //   public string OperatorId { get; set; }
        //3
      //  public string NationalCode { get; set; }
        //3
     //   public string PhoneNumber { get; set; }
        //3
   //     public string ChargePhoneNumber { get; set; }
    }
}