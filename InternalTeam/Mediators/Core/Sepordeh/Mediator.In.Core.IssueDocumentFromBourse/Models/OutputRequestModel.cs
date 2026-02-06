using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.IssueDocumentFromBourse.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {

            var accountNumberList = inputRequestModel.DocumentItem.Where(x => x.IsDebtor == true).Select(x => x.AccountNumber).ToList();

            if (accountNumberList.Any())
            {
                if (inputRequestModel.PlanUniqueNumber != null)
                {
                    var inquiryList = new List<InquiryAttorneyDeposit>();
                    foreach (var account in accountNumberList)
                    {
                        inquiryList.Add(
                        new InquiryAttorneyDeposit
                        {
                            PlanUniqueNumber = inputRequestModel.PlanUniqueNumber ?? 0,
                            DepositNumber = account

                        });
                    }
                    dispatcherMessage.SecondaryBodyBytes = inquiryList.ToJson().ConvertToBytes();
                    dispatcherMessage.EndPointModel.EndPointUri += "ModernBanking/BatchInquiryAttorneyDeposit";

                }
                else if (inputRequestModel.BrokerId != null && inputRequestModel.BrokerId != 0)
                {

                    List<InquiryBrokerDepositNumberInputRequestModel> inquiryList = new List<InquiryBrokerDepositNumberInputRequestModel>();
                    foreach (var item in accountNumberList)
                    {
                        inquiryList.Add(new InquiryBrokerDepositNumberInputRequestModel { DepositNumber = item, BrokerId = inputRequestModel.BrokerId.ToSafeInt() });
                    }
                    dispatcherMessage.SecondaryBodyBytes = inquiryList.ToJson().ConvertToBytes();
                    dispatcherMessage.EndPointModel.EndPointUri += "ModernBanking/BatchInquiryBrokerDepositNumber";
                    dispatcherMessage.SetExtraValue("ServiceCallName", "InquiryDepositNumber");
                }
                else
                {
                    throw new MediatorException("ValidationFailed", 1038, new List<ErrorItem>() {
                        new ErrorItem(){ Code =3064 , ParamName = "PlanUniqueNumber" ,ParamPath = "PlanUniqueNumber" },
                        new ErrorItem(){ Code=3064 , ParamName = "BrokerId" ,ParamPath = "BrokerId"  },
                        });
                }
            }
            else
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.IssueDocument");
        }

        public class InquiryBrokerDepositNumberInputRequestModel
        {
            public string DepositNumber { get; set; }
            public int BrokerId { get; set; }
        }


        public class InquiryAttorneyDeposit
        {
            public long PlanUniqueNumber { get; set; }
            public string DepositNumber { get; set; }
        }
    }
}
