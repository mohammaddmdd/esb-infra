using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Core.LoadCommissionGroupInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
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
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                if (responseModel.CommissionGroupVO.Any(x => x.RsCode == "AC_01"))
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", "AC_01");
                    dispatcherMessage.EndPointResponse = SetSuccessResult(message, responseModel);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(801);
                    dispatcherMessage.EndPointResponse = SetErrorResult(message, responseModel.CommissionGroupVO.Select(vo => vo.ErrorMessage));
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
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
                                                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/initialization"" currentBranch=""{currentBranch}"">
                                                                        <usecase name=""load-commission-group-info-service"" subsystem=""gl"" pattern=""pattern/load-commission-group-info-service.txt"">
                                                                            <request no=""1"">
                                                                                <parameter key=""commissionCode"" value=""{requestModel.CommissionCode}"" type=""constant""/>
                                                                                <parameter key=""groupName"" value=""{requestModel.GroupName}"" type=""constant""/>
                                                                            </request>
                                                                        </usecase>
                                                                    </usecases>
                                                                 </list>";
        }

        private string SetSuccessResult(Message message, ResponseModel responseModel)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                ResultData = responseModel.CommissionGroupVO.Select(vo => new
                {
                    vo.GroupName,
                    vo.GroupCode,
                    vo.TransactionCode,
                    CommissionGroupParams = vo.CommissionGroupParams.CommissionGroupParam.Select(param => new
                    {
                        GroupParamCode = param.Code,
                        GroupParamName = param.Alias
                    }),
                    Commissions = vo.Commissions.CommissionVO.Select(commissionVo => new
                    {
                        commissionVo.CommissionCode,
                        commissionVo.CommissionName,
                        CommissionTopic = commissionVo.CommissionTopicVOs.CommissionTopicVO,
                        commissionVo.ReverseFormulaCode,
                        commissionVo.ReceiveFormulaCode,
                        ReceiveFunction = commissionVo.ReceiveFuction,
                        ReceiveFunctionParamName = commissionVo.ReceiveFuctionParamName,
                        ReverseFunction = commissionVo.ReverseFuction,
                        ReverseFunctionParamName = commissionVo.ReverseFuctionParamName,
                        commissionVo.DiscountPermission,
                        ReceiveFormulaAliases = commissionVo.ReceiveFormulaAliases.CommissionFormulaAliasVO.Select(aliasVo => new
                        {
                            ReceiveFormulaAlias = aliasVo.Alias,
                            ReceiveFormulaVariableName = aliasVo.VariableName
                        }),
                        ReverseFormulaAliases = commissionVo.ReverseFormulaAliases.CommissionFormulaAliasVO.Select(aliasVo => new
                        {
                            ReverseFormulaAlias = aliasVo.Alias,
                            ReverseFormulaVariableName = aliasVo.VariableName
                        })
                    })
                }).ToList()
            }.ToJson();
        }

        private string SetErrorResult(Message message, IEnumerable<string> errorMessages)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorMessages.Select(errorMessage => new ErrorItem { Code = 0, Desc = errorMessage }).ToList()
            }.ToJson();
        }
    }
}
