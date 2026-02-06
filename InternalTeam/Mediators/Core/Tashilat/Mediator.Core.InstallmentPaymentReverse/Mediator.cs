using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;

namespace Mediator.Core.InstallmentPaymentReverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContent.JsonDeserialize<RequestModel>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""unreceive-installment"">
            <parameter key=""fileNumber"" value=""{requestItem.FileNumber}""/>
            <parameter key=""transactionCode"" value=""{requestItem.TransactionCode}""/>
          <parameter key=""location"" value=""{requestItem.Location}""/>
        </usecase>
</usecases>
</list>
";
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

            string endpointResponse;
            if (deserializedResult is List)
            {
                var result = deserializedResult as List;
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.SearchLoanFileVO.FirstOrDefault().RsCode);

                if (result.SearchLoanFileVO.FirstOrDefault().RsCode.ToLower() == "lo_01")
                {
                    endpointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss"),
                    }.ToJson();
                }
                else
                    endpointResponse = UnsuccessfulResult(result.SearchLoanFileVO.FirstOrDefault().ErrorMessage, message.RsCode);
            }
            else
            {
                var result = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                endpointResponse = UnsuccessfulResult(result.errorMessage, message.RsCode);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";

        }

        private static string UnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}
