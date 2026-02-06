using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models
{
    [XmlType("com.fanap.business.deposit.valueobjects.GeneralVO")]
    public class GeneralVOTest
    {
        public string rsCode { get; set; }

        public string transactionCode { get; set; }

        public otherValues otherValues { get; set; }

        public string errorMessage { get; set; }

        public string responseTimeMillis { get; set; }

        public string requestDateTime { get; set; }

        public string responseDateTime { get; set; }
    }
}