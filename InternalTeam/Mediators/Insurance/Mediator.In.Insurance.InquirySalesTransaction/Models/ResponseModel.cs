using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Xml.Serialization;

namespace Mediator.In.Insurance.InquirySalesTransaction.Models
{
    public class ResponseModel
    {
       
        public string TransactionDate { get; set; }
        public TransactionState State { get; set; }
        public string ResponseBody { get; set; }
    }
}