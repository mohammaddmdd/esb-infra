using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.GetIbanByDepositNumber.Models
{
    internal class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                 <list version=""2"">
                  <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                         <usecase name=""get-iban-by-deposit-number"">
                         <parameter type=""constant"" value=""{inputRequestModel.DepositNumber}"" key=""depositNumber""/>
                  </usecase>
                  </usecases>
                  </list>";
        }
    }
}
