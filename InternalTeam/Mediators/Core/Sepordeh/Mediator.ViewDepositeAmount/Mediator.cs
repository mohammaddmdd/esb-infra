using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.ViewDepositeAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var corePassword = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];
                var requestString = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestString.JsonDeserialize<RequestModel>();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>                    
                                <list>
                                <usecases username=""{username}"" password=""{corePassword}"" currentBranch=""{currentBranch}"" ip=""{ip}"" basedir=""/resources/service_patterns"" addressmode=""relative"">
                                <usecase pattern=""view-deposit-amount.txt"" subsystem=""deposit"" name=""VIEW_DEPOSIT_AMOUNT"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                        	        <parameter type=""constant"" value=""{requestItem.DepositeNumber}"" key=""depositNumber""/>
                        	        <parameter type=""query"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR' "" key=""currencies""/>
                                </request>
                                </usecase>
                                </usecases>
                                </list>";

                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUrl;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse));
            var element = XElement.Load(stream);
            var rsCode = element.Descendants().Last(n => n.Name == "rsCode").Value;
            var currentAmount = element.Descendants().Single(n => n.Name == "currentAmount").Value;
            var currentWithdrawableAmount = element.Descendants().Single(n => n.Name == "currentWithdrawableAmount").Value;

            if (rsCode.ToLower() == "de_01")
            {
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    Message = message.FaMessage,
                    message.RsCode,
                    CurrentAmount = currentAmount,
                    CurrentWithdrawableAmount = currentWithdrawableAmount
                }.ToJson();
            }
            else
            {
                var message = await requestManager.GetResultMessageByRsCode(1187);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    Message = message.FaMessage,
                    message.RsCode
                }.ToJson();
            }

        }

        public class RequestModel
        {
            public string DepositeNumber { get; set; }
        }

    }
}
