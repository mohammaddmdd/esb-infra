using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.IO;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Core.DepositIbanInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
            var content = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
            string destinationIban = "";

            if (string.IsNullOrEmpty(content))
            {
                try
                {
                    destinationIban = dispatcherMessage.InputContentType.ToLowerInvariant() == "application/json"
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>().DestinationIBAN
                    : XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes)).GetXmlPropValue("destinationIBAN");
                }
                catch (Exception ex)
                {
                    logger.MediatorInFlowCatch(ex.Message, ex);
                }
            }
            else
            {
                try
                {
                    destinationIban = content.JsonDeserialize<Request>()?.DestinationIBAN;
                }
                catch (Exception ex)
                {
                    logger.MediatorInFlowCatch(ex.Message, ex);
                }
            }

            if (string.IsNullOrWhiteSpace(destinationIban))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }

            var mediatorOptions = dispatcherMessage.ApiOptions;
            string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                               <list>
                                   <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                       <usecase usePattern=""true"" pattern=""deposit-iban-inquiry-send.txt"" subsystem=""deposit"" name=""deposit-iban-inquir-send"">
                                           <request no=""1"">
                                               <parameter key=""isGovernmentAccount"" value=""False"" type=""constant"" />
                                               <parameter key=""depositIBAN"" value=""{destinationIban}"" type=""constant"" />
                                               <parameter key=""bankId"" value="" select b.id from Bank b where b.swiftCode ='BKMTIRTHXXX'"" type=""query"" />
                                               <parameter key=""printErrorInResultPage"" value=""false"" type=""constant"" />
                                               <parameter key=""inquiryAmount"" value="""" type=""constant"" />
                                               <parameter key=""billIdentification"" value="""" type=""constant"" />
                                           </request>
                                           <request no=""2"">
                                               <parameter key=""depositIBAN"" value=""{destinationIban}"" type=""constant"" />
                                           </request>
                                       </usecase>
                                   </usecases>
                               </list>";
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            Message message;
            dynamic serializedResult = null;
            string result;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<Response>());

            if (serializedResult is Response castModel)
            {
                message = await requestManager.GetThirdPartyResultMessages("Core", castModel.rsCode);
                result = message.RsCode == 1 ? SuccessResult.Set(message, castModel).ToJson() : FaildeResult.Set(message).ToJson();                
            }
            else
            {
                var generalModel = (serializedResult as GeneralVO);
                message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                result = FaildeResult.Set(message).ToJson();
            }
            dispatcherMessage.FlowState = message.RsCode == 1;
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.SetExtraValue("ibanInfoMediator.CI.WithdrawFreeWayTolls".ToUpperInvariant(), result);
        }
    }
}
