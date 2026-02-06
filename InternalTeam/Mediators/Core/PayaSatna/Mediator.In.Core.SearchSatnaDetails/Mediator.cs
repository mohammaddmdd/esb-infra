using Mediator.In.Core.SearchSatnaDetails.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.SearchSatnaDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystem", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                var inputRequest = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.INQUIRYSATNA.START");

                var requestModel = !string.IsNullOrEmpty(inputRequest) ?
                    inputRequest.JsonDeserialize<RequestModel>() :
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (!isNewSatnaSystem)
                {
                    if (!string.IsNullOrEmpty(requestModel.TransactionId))
                    {
                        var tranKind = dispatcherMessage.GetExtraValue<string>("TransactionKind");
                        var kind = TransactionKind.Satna;
                        //if (!string.IsNullOrEmpty(requestModel.TypeId) && requestModel.TypeId.ToLower() == "b2b")
                        //    kind = TransactionKind.SatnaB2B;
                        if (!string.IsNullOrEmpty(requestModel.TypeId) && requestModel.TypeId.ToLower() == "b2c")
                            kind = TransactionKind.SatnaB2C;
                        else if (!string.IsNullOrEmpty(tranKind))
                        {
                            if (Enum.TryParse(tranKind, out TransactionKind transactionkind))
                            {
                                kind = transactionkind;
                            }
                        }
                        var trxResult = await requestManager.GetRequestTransactionId(dispatcherMessage, requestModel.TransactionId, kind);
                        if (trxResult.IsSuccess)
                            requestModel.TransactionId = trxResult.RequestTransactionId;
                        else
                            throw new MediatorException("Error in Get RequestTrxId", trxResult.RsCode);
                    }
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage, requestModel);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
                else
                {
                    //var mediatorName = !string.IsNullOrEmpty(dispatcherMessage.MediatorNamespace) ? dispatcherMessage.MediatorNamespace : dispatcherMessage.GetMediatorName();
                    dispatcherMessage.ModuleApiSteps.First(ma => ma.NameSpace.ToLowerInvariant()
                        == (!string.IsNullOrEmpty(dispatcherMessage.MediatorNamespace) ? dispatcherMessage.MediatorNamespace : dispatcherMessage.GetMediatorName())
                        .ToLowerInvariant()).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/Satna/SearchSatnaDetails";
                    dispatcherMessage.SecondaryBodyBytes = requestModel.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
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

                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystem", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                if (!isNewSatnaSystem)
                {
                    dynamic deserializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<C2CReturnVOs>());

                    if (deserializedResult is C2CReturnVOs responseModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);

                        if (message.RsCode != 1 && !string.IsNullOrEmpty(responseModel.ErrorMessage))
                            message.FaMessage = responseModel.ErrorMessage;

                        if (dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                        {
                            if (responseModel.C2CReturnVOList != null && responseModel.C2CReturnVOList.C2CReturnVO != null && responseModel.C2CReturnVOList.C2CReturnVO.Any())
                            {
                                message = await requestManager.GetResultMessageByRsCode(1);
                                dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode(1122);
                                message.FaMessage = string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage;
                                dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                            }
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else
                    {
                        var result = deserializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                        if (!string.IsNullOrEmpty(result.errorMessage))
                            message.FaMessage = result.errorMessage;
                       
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }

                else //isNewSatnaSystem
                {
                    //dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse;
                }
                
                dispatcherMessage.ContentType = "application/json";
                
                if (dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                {
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.IsPreMediationStep = true;
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        #region Private Methods
        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""search-c2c-messages"" transactionId="""">
                            <parameter key=""firstResult"" value=""{requestModel.FirstResult}"" type=""constant""/>
                            <parameter key=""maxResult"" value=""{requestModel.MaxResult}"" type=""constant""/>
                            <parameter key=""senderDepositNumberOrIban"" value=""{requestModel.SourceDepositNumberOrIban}"" type=""constant""/>
                            <parameter key=""destIban"" value=""{requestModel.DestinationIban}"" type=""constant""/>
                            <parameter key=""referenceNumber"" value=""{requestModel.ReferenceNumber}"" type=""constant""/>
                            <parameter key=""userReferenceNumber"" value=""{requestModel.UserReferenceNumber}"" type=""constant""/>
                            <parameter key=""typeId"" value=""{requestModel.TypeId}"" type=""constant""/>
                            <parameter key=""requestFromDate"" value=""{requestModel.RequestFromDate}"" type=""constant""/>
                            <parameter key=""requestToDate"" value=""{requestModel.RequestToDate}"" type=""constant""/>
                            <parameter key=""costFrom"" value=""{requestModel.FromAmount}"" type=""constant""/>
                            <parameter key=""costTo"" value=""{requestModel.ToAmount}"" type=""constant""/>
                            <parameter key=""transactionNumber"" value=""{requestModel.TransactionNumber}"" type=""constant""/>
                            <parameter key=""transactionId"" value=""{requestModel.TransactionId}"" type=""constant""/>
                            <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                            <parameter key=""branchCode"" value=""{requestModel.BranchCode}"" type=""constant""/>
                            <parameter key=""statusId"" value=""{requestModel.Status}"" type=""constant""/>
                            <parameter key=""receiverFirstName"" value=""{requestModel.ReceiverFirstName}"" type=""constant""/>
                            <parameter key=""receiverLastName"" value=""{requestModel.ReceiverLastName}"" type=""constant""/>
                            <parameter key=""requestFromTime"" value=""{requestModel.RequestFromTime}"" type=""constant""/>
                            <parameter key=""requestToTime"" value=""{requestModel.RequestToTime}"" type=""constant""/>
                        </usecase>
                        </usecases>
                        </list>";
        }
        #endregion
    }
}
