using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.TransferPayaRequest.Models
{
    public class NewPayaResponseModel
    {
        [XmlElement(ElementName = "IsSuccess")]
        public bool IsSuccess { get; set; }

        [XmlElement(ElementName = "Message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "RsCode")]
        public int RsCode { get; set; }
        
        [XmlElement(ElementName = "ResultData")]
        public ResultDataModle ResultData { get; set; }

        [XmlElement(ElementName = "ErrorList")]
        public List<ErrorItem> ErrorList { get; set; }

        public class ResultDataModle
        {
            [XmlElement(ElementName = "Amount")]
            public decimal? Amount { get; set; }
            
            [XmlElement(ElementName = "RecieverFullName")]
            public string RecieverFullName { get; set; }
           
            [XmlElement(ElementName = "DestinationIban")]
            public string DestinationIban { get; set; }
            
            [XmlElement(ElementName = "Description")]
            public string Description { get; set; }
            
            [XmlElement(ElementName = "TransactionDate")]
            public string TransactionDate { get; set; }
            
            [XmlElement(ElementName = "TransactionId")]
            public string TransactionId { get; set; }
            
            [XmlElement(ElementName = "EndToEndId")]
            public string EndToEndId { get; set; }
            
            [XmlElement(ElementName = "TransactionCode")]
            public string TransactionCode { get; set; }
        }
    }
}

