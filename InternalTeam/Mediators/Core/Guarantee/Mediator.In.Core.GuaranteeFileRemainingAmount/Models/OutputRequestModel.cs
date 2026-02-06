using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GuaranteeFileRemainingAmount.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">                            
                            <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">                            
                            <usecase name=""guarantee-file-remaining-amount-service"">                            
                            <parameter value=""{inputRequestModel.GuaranteeFileCode}"" key=""guaranteeFileCode""/>                            
                            </usecase>                           
                            </usecases>                            
                            </list>";
        }
    }
}