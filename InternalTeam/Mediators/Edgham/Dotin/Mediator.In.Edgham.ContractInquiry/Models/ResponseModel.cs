using System;
using System.Collections.Generic;

namespace Mediator.In.Edgham.ContractInquiry.Models
{
    public class ResponseModel
    {
        public string Uid { get; set; }
        public string Description { get; set; }
        public string StatusCode { get; set; }
        public string BankExclusiveStatusCode { get; set; }
        public string BankExclusiveStatusName { get; set; }
        public string Time { get; set; }
        public List<Data> Data { get; set; }
    }

    public class Data
    {
        public DateTime? DueDate { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal InstallmentRatioFromOrigin { get; set; }
        public decimal InstallmentRatioFromCommission { get; set; }
        public decimal Delay { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
