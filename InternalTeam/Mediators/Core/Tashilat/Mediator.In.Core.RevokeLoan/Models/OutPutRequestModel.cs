using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.RevokeLoan.Models
{
    public class OutPutRequestModel
    {
        public static string GenerateCoreXmlRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""revoke-loan"">
                                    <parameter key=""fileNumber"" value=""{requestModel.Number}""/>
                                    <parameter key=""revokeDescription"" value=""{requestModel.RevokeDescription}""/>
                                    <parameter key=""reasonCode"" value=""{requestModel.ReasonCode}""/>
                                    <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}""/>
                                    <parameter key=""location"" value=""{requestModel.Location}""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
