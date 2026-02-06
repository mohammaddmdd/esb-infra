using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.IssueDocumentForBourse.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
           var accountNumberList = inputRequestModel.DocumentItem.Where(x => x.IsDebtor == false).Select(x => x.AccountNumber).ToList();
            
            if(accountNumberList.Any()) {
                List<InquiryBrokerDepositNumberInputRequestModel> inquiryList = new List<InquiryBrokerDepositNumberInputRequestModel>();
                foreach (var item in accountNumberList)
                {
                    inquiryList.Add(new InquiryBrokerDepositNumberInputRequestModel { DepositNumber = item, BrokerId = inputRequestModel.BrokerId });
                }
                dispatcherMessage.SecondaryBodyBytes = inquiryList.ToJson().ConvertToBytes();
            }
           else
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.IssueDocument");
        }

        public class InquiryBrokerDepositNumberInputRequestModel
        {
            public string DepositNumber { get; set; }
            public int BrokerId { get; set; }
        } 
    }
}
