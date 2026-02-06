using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CI.TransferSatnaReq
{
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class satnaRequest : TransactionalRequestModel
    {
        public satnaRequest(XElement element)
        {
            destinationAddress = element.GetXmlPropValue("destinationAddress");
            destinationBranchCode = byte.Parse(element.GetXmlPropValue("destinationBranchCode"));
            destinationFirstName = element.GetXmlPropValue("destinationFirstName");
            destinationIBAN = element.GetXmlPropValue("destinationIBAN");
            destinationLastName = element.GetXmlPropValue("destinationLastName");
            destinationPostalCode = element.GetXmlPropValue("destinationPostalCode");
            optionalDescription = element.GetXmlPropValue("optionalDescription");
            sourceIBAN = element.GetXmlPropValue("sourceIBAN");
            specialNumber = element.GetXmlPropValue("specialNumber");
            transactionAmount = element.GetXmlPropValue("transactionAmount");
            transactionDate = element.GetXmlPropValue("transactionDate");
            destinationNationalCode = element.GetXmlPropValue("destinationNationalCode");
            destinationPhoneNumber = element.GetXmlPropValue("destinationPhoneNumber");
            transactionTime = element.GetXmlPropValue("transactionTime");
        }

        public string destinationAddress { get; set; }
        public byte destinationBranchCode { get; set; }
        public string destinationFirstName { get; set; }
        public string destinationIBAN { get; set; }
        public string destinationLastName { get; set; }
        public string destinationNationalCode { get; set; }
        public string destinationPhoneNumber { get; set; }
        public string destinationPostalCode { get; set; }
        public string optionalDescription { get; set; }
        public string sourceIBAN { get; set; }
        public string specialNumber { get; set; }
        public string transactionAmount { get; set; }
        public string transactionDate { get; set; }
        public string transactionTime { get; set; }

        public bool IsValid()
        {
            return
                !string.IsNullOrWhiteSpace(destinationIBAN) &&
                !string.IsNullOrWhiteSpace(destinationFirstName) &&
                !string.IsNullOrWhiteSpace(destinationLastName) &&
                !string.IsNullOrWhiteSpace(sourceIBAN) &&
                !string.IsNullOrWhiteSpace(transactionAmount) &&
                !string.IsNullOrWhiteSpace(transactionDate);
        }
    }
}