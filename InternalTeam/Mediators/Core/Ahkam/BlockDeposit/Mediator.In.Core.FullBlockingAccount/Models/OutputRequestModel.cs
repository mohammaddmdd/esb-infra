using Mediator.In.Core.FullBlockingAccount.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.FullBlockingAccount.Models
{
    internal class OutputRequestModel
    {
        public static string CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel request, string requestTranasctionId)
        {
            var userName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var passWord = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                     <list version=""2"">
                       <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                         <usecase name=""full-blocking-account""  transactionId=""{requestTranasctionId}"">
                             <parameter key=""transactionDate"" value=""{request.TransactionDate}"" type=""constant""/>
                             <parameter key=""transactionTime"" value=""{request.TransactionTime}"" type=""constant""/>
                             <parameter key=""iban"" value=""{request.Iban}"" type=""constant""/>
                             <parameter key=""operatorCode"" value=""{request.OperatorCode}"" type=""constant""/>
                             <parameter key=""terminalNumber"" value=""{request.TerminalNumber}"" type=""constant""/>
                             <parameter key=""reasonBlockingAccount"" value=""{request.ReasonBlockingAccount}"" type=""constant""/>
                             <parameter key=""letterDate"" value=""{request.LetterDate}"" type=""constant""/>
                             <parameter key=""letterNumber"" value=""{request.LetterNumber}"" type=""constant""/>
                             <parameter key=""applicant"" value=""{request.Applicant}"" type=""constant""/>
                         </usecase>
                       </usecases>
                     </list>";  
        }
    }
}
