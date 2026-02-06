using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchCarrierChequeState.Models
{
    internal class OutputRequestModel
    {
        public  static string GenerateCoreRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var ascension = requestItem.Ascension.HasValue ? $@"<parameter type=""constant"" key=""ascension"" value=""{requestItem.Ascension}""/>" : "";
           
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                              basedir=""/resources/service_patterns"">
                        <usecase name=""api-search-cheque-deposit-in-carrier-cheque-infos"" subsystem=""cheque""
                                 pattern=""api-search-cheque-deposit-in-carrier-cheque-infos.txt"">
                            <request no=""1"">
                                <parameter type=""constant"" key=""sayadSerialNumber"" value=""{requestItem.SayadId}""/>
                                <parameter type=""constant"" key=""nationalCode"" value=""{requestItem.NationalCode}""/>
                                <parameter type=""constant"" key=""firstIndex"" value=""{requestItem.FirstIndex}""/>
                                <parameter type=""constant"" key=""requestCount"" value=""{requestItem.RequestCount}""/>
                                {ascension}
                                 <parameter type=""constant"" key=""bankCode"" value=""{requestItem.BankCode}""/>
                                <parameter type=""constant"" key=""chequeNumber"" value=""{requestItem.ChequeNumber}""/>
                                <parameter type=""constant"" key=""chequeDate"" value=""{requestItem.ChequeDate}""/>
                                <parameter type=""constant"" key=""chequeAmount"" value=""{requestItem.ChequeAmount}""/>
                                <parameter type=""constant"" key=""chequeState"" value=""{requestItem.ChequeState}""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";
        }
    }
}
