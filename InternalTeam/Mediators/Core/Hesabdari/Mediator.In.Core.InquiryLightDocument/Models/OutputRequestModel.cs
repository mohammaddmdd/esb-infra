using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.InquiryLightDocument.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""inquiry-light-document"">
                                    <parameter key=""transactionCode"" value=""{inputRequest.TransactionCode}"" type=""constant""/>
                                    <parameter key=""documentNumber"" value=""{inputRequest.DocumentNumber}"" type=""constant""/>
                                    <parameter key=""transactionId"" value=""{inputRequest.TransactionId}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
