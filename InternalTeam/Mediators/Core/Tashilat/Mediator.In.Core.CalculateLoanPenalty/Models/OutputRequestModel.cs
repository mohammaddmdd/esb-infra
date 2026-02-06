using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CalculateLoanPenalty.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel,DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""calculate-loan-penalty"">
                                    <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
                                    <parameter key=""installmentNumber"" value=""{inputRequestModel.InstallmentNumber}""/>
                                    <parameter key=""penlatyCalculationDate"" value=""{inputRequestModel.PenlatyCalculationDate}""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
