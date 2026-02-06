using Mediator.In.Core.UpdateCustomerRelation.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UpdateCustomerRelation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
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
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializeResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());
                if (serializeResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    dispatcherMessage.EndPointResponse = message.RsCode == 1
                        ? ResultModel.Set(true, message.FaMessage, message.RsCode)
                        : ResultModel.Set(false, string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage, message.RsCode);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                                <usecase pattern=""update-customer-relation-for-service.txt"" subsystem=""customer"" name=""update-customer-relation-for-service"">
                                                    <request no=""1"">
                                                        <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                                                        <parameter key=""relatedCustomerNumber"" value=""{requestModel.RelatedCustomerNumber}"" type=""constant""/>
                                                        <parameter key=""relationType"" value=""{requestModel.RelationType}"" type=""constant""/>
                                                        {AddOptionalTags(requestModel)}
                                                    </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }

        private string AddOptionalTags(RequestModel requestModel)
        {
            var optionalTags = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(requestModel.SharePercent))
                optionalTags.Append($@"<parameter key=""sharePercent"" value=""{requestModel.SharePercent}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.StartDate))
                optionalTags.Append($@"<parameter key=""startDate"" value=""{requestModel.StartDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.EndDate))
                optionalTags.Append($@"<parameter key=""endDate"" value=""{requestModel.EndDate}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.VotingRights))
                optionalTags.Append($@"<parameter key=""votingRights"" value=""{requestModel.VotingRights}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ManualId))
                optionalTags.Append($@"<parameter key=""manualId"" value=""{requestModel.ManualId}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Signature))
                optionalTags.Append($@"<parameter key=""signature"" value=""{requestModel.Signature}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.ProxyNumber))
                optionalTags.Append($@"<parameter key=""proxyNumber"" value=""{requestModel.ProxyNumber}"" type=""constant""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.UnLimitedDate))
                optionalTags.Append($@"<parameter key=""unLimitedDate"" value=""{requestModel.UnLimitedDate}"" type=""constant""/>");

            return optionalTags.ToString();
        }
    }
}
