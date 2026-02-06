using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.GetDepositInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var depositNumber = dispatcherMessage.GetExtraValue<string>("DepositNumber");
                if (string.IsNullOrEmpty(depositNumber))
                {
                    if (dispatcherMessage.BodyBytes is null)
                        throw new MediatorException("Extra value and bodyBytes are Empty", 1038);
                    depositNumber = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>().DepositNumber;
                }

                var options = dispatcherMessage.ApiOptions;
                var coreUserName = options["CoreHttpUsecaseRunnerUsername"];
                var corePassword = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                var message = $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                        <list>
                        <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{branch}"" 
                        password=""{corePassword}"" username=""{coreUserName}"">
                        <usecase name=""VIEW_DEPOSIT_INFO"" subsystem=""deposit"" pattern=""view-deposit-info.txt"">
                             <request no=""1""/> 
	                         <request no=""2""/>   
	                         <request no=""3"">  
	                         <parameter key=""depositNumber"" value=""{depositNumber}"" type=""constant""/> 
	                         </request> 
	                         </usecase>   
	                         </usecases>
	                         </list>";

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.X_Www_Form_Urlencoded_Content = message;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
               throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async cancellationToken => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositGeneralInfo>());

            string endpointResponse;
            if (deserializedResult is DepositGeneralInfo depositGeneralInfo)
            {

                var message = await requestManager.GetThirdPartyResultMessages("core", depositGeneralInfo.RsCode);
                if (message.RsCode == 1)
                {

                    var iban = depositGeneralInfo.OtherValues?.GetValue("iban");
                    endpointResponse = SetSuccessResult(depositGeneralInfo, message, dispatcherMessage.GetExtraValue<string>("DepositNumber"));
                    dispatcherMessage.SetExtraValue("Iban", iban);
                }
                else
                {
                    endpointResponse = SetUnccessResult(message.FaMessage, message.RsCode);
                    dispatcherMessage.FlowState = false;
                }
            }
            else
            {
                var generalModel = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("core", generalModel.rsCode);
                endpointResponse = SetUnccessResult(generalModel.errorMessage, message.RsCode);
                dispatcherMessage.FlowState = false;

            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";

        }

        private string SetSuccessResult(DepositGeneralInfo generalInfo, Message message, string mainDepositNumber)
        {

            return new ResultModel
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    CurrencyName = generalInfo.CurrencyVOs?.CurrencyVO?.CurrencyName ?? "",
                    CurrencyISOCode = generalInfo.CurrencyVOs?.CurrencyVO?.CurrencyISOCode ?? "",
                    CurrencySwiftCode = generalInfo.CurrencyVOs?.CurrencyVO?.CurrencySwiftCode ?? "",
                    DepositName = generalInfo.DepositName,
                    DepositNumber = generalInfo.DepositNumber,
                    DepositTypeNum = generalInfo.DepositType.Number,
                    DepositTypeTitle = generalInfo.DepositType.Title,
                    DepositTypeKind = generalInfo.DepositType.DepositTypeKind,
                    IsSpecial = generalInfo.DepositType.IsSpecial,
                    WithdrawRight = generalInfo.DepositType.WithdrawRight, //
                    DepositRight = generalInfo.DepositType.DepositRight, //
                    CanOverWithdraw = generalInfo.DepositType.CanOverWithdraw, //
                    HasSupporter = generalInfo.DepositType.HasSupporter, //
                    CanOpenDeposit = generalInfo.DepositType.CanOpenDeposit, //
                    IsExternal = generalInfo.DepositType.IsExternal, //
                    ParentNumber = generalInfo.DepositType?.ParentNumber ?? "",
                    CustomerName = generalInfo.CustomerRelationInfos?.CustomerRelationInfoVO.CustomerName ?? "",
                    CustomerNumber = generalInfo.CustomerRelationInfos?.CustomerRelationInfoVO.CustomerNumber ?? "",
                    Portion = generalInfo.CustomerRelationInfos?.CustomerRelationInfoVO.Portion ?? "",
                    CustomerType = generalInfo.CustomerRelationInfos?.CustomerRelationInfoVO.Type ?? "",
                    TypeCode = generalInfo.CustomerRelationInfos?.CustomerRelationInfoVO.TypeCode ?? "",
                    SignType = generalInfo.CustomerRelationInfos?.CustomerRelationInfoVO.SignType ?? "",
                    DepositOpeningDate = generalInfo.OtherValues?.GetValue("depositOpeningDate") ?? "",
                    DepositIsReal = generalInfo.OtherValues?.GetValue("depositIsReal") ?? "",
                    DepositSerialNumber = generalInfo.OtherValues?.GetValue("depositSerialNumber") ?? "",
                    DepositBranchCode = generalInfo.OtherValues?.GetValue("depositBranchCode") ?? "",
                    Iban = generalInfo.OtherValues?.GetValue("iban") ?? "",
                    MainCustomerNumber = generalInfo.OtherValues?.GetValue("mainCustomerNumber") ?? "",
                    FullHolderCustomerNumber = generalInfo.OtherValues?.GetValue("fullHolderCustomerNumber") ?? "",
                }
            }.ToJson();
        }

        private string SetUnccessResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                Message = message,
                RsCode = rsCode

            }.ToJson();
        }
    }
}
