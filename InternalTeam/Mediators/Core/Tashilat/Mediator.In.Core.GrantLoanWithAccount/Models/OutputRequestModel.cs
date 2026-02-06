using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.GrantLoanWithAccount.Models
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
                            <usecase name=""grant-loan-with-account"">
                                <parameter key=""branchGroup"" value=""{inputRequest.BranchGroup}""/>
                                <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}""/>
                                <parameter key=""loanTypeCode"" value=""{inputRequest.LoanTypeCode}""/>
                                <parameter key=""requestedAmount"" value=""{inputRequest.RequestedAmount}""/>
                                <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}""/>
                                <parameter key=""accountNumber"" value=""{inputRequest.AccountNumber}""/>
                                <parameter key=""lifeInsuranceCode"" value=""{inputRequest.LifeInsuranceCode}""/>
                                <parameter key=""hasLifeInsurance"" value=""{(inputRequest.HasLifeInsurance.HasValue ? inputRequest.HasLifeInsurance.ToSafeBool() : string.Empty)}""/>
                                <parameter key=""lifeInsuranceTaxDepositNumber"" value=""{inputRequest.LifeInsuranceTaxDepositNumber}""/>
                                <parameter key=""lifeInsuranceTaxAccountNumber"" value=""{inputRequest.LifeInsuranceTaxAccountNumber}""/>
                            </usecase>
                        </usecases>
                        </list>";



        }
    }
}
