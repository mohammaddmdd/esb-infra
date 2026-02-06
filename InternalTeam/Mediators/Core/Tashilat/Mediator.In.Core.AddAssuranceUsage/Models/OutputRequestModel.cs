using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddAssuranceUsage.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" >
                            <usecase name=""add-assuranceUsage"">
                                <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" />
                                <parameter key=""identifier"" value=""{inputRequestModel.Identifier}"" />
                                <parameter key=""assuranceSerial"" value=""{inputRequestModel.AssuranceSerial}"" />
                                <parameter key=""usedCost"" value=""{inputRequestModel.UsedCost}"" />
                                <parameter key=""rateId"" value=""{inputRequestModel.RateId}"" />
                                <parameter key=""system"" value=""{inputRequestModel.System}"" />
                                <parameter key=""isOthersAssurance"" value=""{inputRequestModel.IsOthersAssurance}"" />
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
