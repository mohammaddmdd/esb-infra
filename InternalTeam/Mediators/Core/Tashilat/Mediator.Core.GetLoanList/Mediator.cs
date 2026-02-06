using Mediator.Core.GetLoanList.Helpers;
using Mediator.Core.GetLoanList.Model;
using Mediator.Core.GetLoanList.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.GetLoanList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.RequestValidate(inputRequestModel);

                if (!string.IsNullOrEmpty(inputRequestModel.FileNumber))
                    dispatcherMessage.SetExtraValue("FileNumber", inputRequestModel.FileNumber);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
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
                if (dispatcherMessage.EndPointResponse != "<list/>\n")
                {
                    dynamic deserializedResult = null;
                    await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                    if (deserializedResult is ResponseModel)
                    {
                        var result = deserializedResult as ResponseModel;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.SearchLoanFileVO.FirstOrDefault().rsCode);
                        if (result.SearchLoanFileVO.Any(x => x.rsCode.ToLower() == "lo_01"))
                        {
                            var selectedLoanInstallment = result.SearchLoanFileVO;
                            var fileNumber = dispatcherMessage.GetExtraValue<string>("FileNumber");
                            dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

                            if (string.IsNullOrEmpty(bankName))
                            {
                                logger.LogWarning($"ApiOptions don't have key: BankName");
                                if (!string.IsNullOrEmpty(fileNumber))
                                {
                                    selectedLoanInstallment = result.SearchLoanFileVO.Where(x => x.Number == fileNumber).ToList();
                                }
                            }
                            else if (bankName.ToLower() != "karafarin" && !string.IsNullOrEmpty(fileNumber))
                            {
                                selectedLoanInstallment = result.SearchLoanFileVO.Where(x => x.Number == fileNumber).ToList();
                            }

                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, selectedLoanInstallment);
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(result.SearchLoanFileVO.FirstOrDefault().errorMessage))
                            {
                                message.FaMessage = result.SearchLoanFileVO.FirstOrDefault().errorMessage;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        var result = deserializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                        if (!string.IsNullOrWhiteSpace(result.errorMessage))
                        {
                            message.FaMessage = result.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}