using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.Charging.CharityPayment
{

    public class ResponseModel 
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string ReferenceNo { get; set; }
        public string TraceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string PAN { get; set; }
        public string CompanyNameEn { get; set; }
        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }
    }
}