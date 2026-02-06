using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CoreIntg.PrintAccountBalanceCertificateByReferenceNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,IBackendCacheService cacheService)
        {
            //test----
            string requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContent.JsonDeserialize<PrintAccountBalanceCertificateByReferenceNumber>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
           
            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list>
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                                            basedir=""/resources/service_patterns"">
                                    <usecase usePattern=""true"" pattern=""print-account-balance-certificate-by-reference-number.txt"" subsystem=""deposit""
                                                name=""print-account-balance-certificate-by-reference-number"">
                                        <request no=""1"">
                                            <parameter key=""referenceNumber"" value=""{requestItem.ReferenceNumber}"" type=""constant""/>
                                        </request>
                                    </usecase>
                                </usecases>
                            </list>";
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,IBackendCacheService cacheService)
        {
            var endpointResult = await dispatcherMessage.EndPointResponse.ToString().XmlDeserialize<AccountBalanceCertificateReturnVO>();
            var resultMessage = await requestManager.GetThirdPartyResultMessages("Core", endpointResult.RsCode);

            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = resultMessage.RsCode == 1,
                Message = resultMessage.RsCode == 1?resultMessage.FaMessage:endpointResult.ErrorMessage,
                resultMessage.RsCode,
                endpointResult.Content
            }.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
