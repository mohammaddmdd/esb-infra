using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pichak.InquiryTransferCheque.Models
{
    internal class InquiryTransferChequeStartRequestModel
    {
        public string HolderIdCode { get; set; }
        public string SayadId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }
}
