using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pichak.InquiryTransferCheque.Models.InquiryTransferModels
{
    internal class InquiryTransferRequestModel
    {
        public string ShahabId { get; set; }
        public string SayadId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static InquiryTransferRequestModel CreateRequest(string shahab, InquiryTransferChequeStartRequestModel model)
        {
            return new InquiryTransferRequestModel
            {
                ShahabId = shahab,
                SayadId = model.SayadId,
                IdCode = model.IdCode,
                IdType = model.IdType,
            };
        }
    }
}
