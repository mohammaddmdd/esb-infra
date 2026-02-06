using Mediator.In.Core.GenerateBillSerialNumber.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.GenerateBillSerialNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var getBillStructureForDepositeResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.GetBillStructureForDeposite".ToUpper());
                RequestModel requestModel = null;
                if (string.IsNullOrEmpty(getBillStructureForDepositeResponse))
                {
                    requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                }
                else
                {
                    var getBillStructureForDepositeResultModel = getBillStructureForDepositeResponse.JsonDeserialize<GetBillStructureForDepositeResultModel>();
                    var isDebtor = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<JObject>().Properties().FirstOrDefault(p => p.Name.Equals("IsDebtor", StringComparison.CurrentCultureIgnoreCase)).Value.ToSafeBool();
                    var isCtRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<JObject>().Properties().FirstOrDefault(p => p.Name.Equals("IsCtRequest", StringComparison.CurrentCultureIgnoreCase)).Value.ToSafeBool();

                    if (getBillStructureForDepositeResultModel.IsSuccess && !string.IsNullOrEmpty(getBillStructureForDepositeResultModel.ResultData?.TransferMoneyBillStructure))
                    {
                        logger.LogDebug("getBillStructureSuccess");
                        var getDepositNumberByIbanRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<GetDepositNumberByIbanRequestModel>();
                        var depositNumberByIbanResponseModel = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.CORE.GETDEPOSITNUMBERBYIBAN")?.JsonDeserialize<DepositNumberByIbanResponseModel>();
                        requestModel = new RequestModel
                        {
                            IsDebtor = isDebtor,
                            Key = getBillStructureForDepositeResultModel.ResultData?.TransferMoneyBillStructure,
                            Amount = getDepositNumberByIbanRequestModel?.Amount ?? 0,
                            Value = getDepositNumberByIbanRequestModel?.BillNumber,
                            DepositNumber = depositNumberByIbanResponseModel?.ResultData?.DepositNumber
                        };

                        if (isCtRequest)
                        {
                            dispatcherMessage.EndPointResponse = ResultModel.Set(true, getBillStructureForDepositeResultModel.Message, 1, getDepositNumberByIbanRequestModel?.BillNumber);
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }

                    }
                    else
                    {
                        logger.LogDebug("getBillStructureFailed");
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, getBillStructureForDepositeResultModel.Message, getBillStructureForDepositeResultModel.RsCode);
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                }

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
                logger.MediatorInFlowCatch("InFlowException", exception);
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
                        ? ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.SerialNumber)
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
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        #region Private Methods
        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"
                   <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"" >
                      <usecase usePattern=""true"" pattern=""generate-bill-serialNumber.txt"" subsystem=""deposit"" name=""generate-bill-serialNumber"">
                        <request no=""1"">
                          <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
                          <parameter key=""amount"" value=""{Convert.ToInt64(requestModel.Amount)}"" type=""constant""/>
                          <parameter key=""debtor"" value=""{requestModel.IsDebtor}"" type=""constant""/>
                          <parameter key=""key"" value=""{requestModel.Key}""/>
                          <parameter key=""value"" value=""{requestModel.Value}""/>
                        </request>
                      </usecase>
                    </usecases>
                </list>";
        }
        #endregion
    }
}
