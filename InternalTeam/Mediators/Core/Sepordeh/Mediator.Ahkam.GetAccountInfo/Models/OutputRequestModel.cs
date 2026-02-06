using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ahkam.GetAccountInfo.Models
{
    internal class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string depositNumberOrIban)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""get-account-info"">
                                            <parameter key=""depositNumberOrIBAN"" value=""{depositNumberOrIban}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";
        }
    }
}
