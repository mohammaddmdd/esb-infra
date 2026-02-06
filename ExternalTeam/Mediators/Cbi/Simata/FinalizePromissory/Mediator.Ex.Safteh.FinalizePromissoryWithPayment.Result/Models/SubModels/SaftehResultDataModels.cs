using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result.Models.SubModels
{
    public class SaftehResultData
    {
        public string PromissoryId { get; set; }
        public string MultiSignedPdf { get; set; }
        public long PaymentId { get; set; }
    }
}
