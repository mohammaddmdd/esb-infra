using Mediator.In.Cms.GetCardPANsOfAccountNumbers.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accountNumbers = dispatcherMessage.GetExtraValue<List<string>>("AccountNumbers");
                OutputRequestModel.Create(dispatcherMessage, accountNumbers);
                dispatcherMessage.ContentType = "application/json";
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
                var responseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                if (responseModel == null)
                    throw new MediatorException("GetCardPANsOfAccountNumbers endpoint response is null!", 0);

                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                if (responseModel.ServiceRsCode == "1" || message.RsCode == 1)
                {
                    var inputRequestModel = dispatcherMessage.GlobalInputBody.JsonDeserialize<InputRequestModel>();
                    var getCardPansOfAccountNumbersStartResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CMS.GETCARDPANSOFACCOUNTNUMBERS.START");

                    if (string.IsNullOrEmpty(getCardPansOfAccountNumbersStartResponse))
                    {
                        //User enter account numbers.
                        if (!responseModel.CardPANsOfAccountNumbers.Any())
                        {
                            foreach (var accountNumber in inputRequestModel.AccountNumbers)
                            {
                                responseModel.CardPANsOfAccountNumbers.Add(new CardPansOfAccountNumber { MainAccountNumber = accountNumber, CardPANs = new List<string>() });
                            }
                        }
                        else
                        {
                            foreach (var accountNumber in inputRequestModel.AccountNumbers)
                            {
                                if (!responseModel.CardPANsOfAccountNumbers.Any(item => item.MainAccountNumber == accountNumber))
                                {
                                    responseModel.CardPANsOfAccountNumbers.Add(new CardPansOfAccountNumber
                                    {
                                        MainAccountNumber = accountNumber,
                                        CardPANs = new List<string>()
                                    });
                                }
                            }
                        }
                    }
                    else
                    {
                        //User enter IBAN numbers.
                        var getCardPansOfAccountNumbersStartResponseModel = getCardPansOfAccountNumbersStartResponse.JsonDeserialize<GetCardPansOfAccountNumbersStartResponseModel>();

                        for (int i = 0; i < getCardPansOfAccountNumbersStartResponseModel.ResultData.Count; i++)
                        {
                            if (getCardPansOfAccountNumbersStartResponseModel.ResultData[i].IsSuccess)
                            {
                                responseModel.CardPANsOfAccountNumbers.ForEach(item =>
                                {
                                    if (item.MainAccountNumber == getCardPansOfAccountNumbersStartResponseModel.ResultData[i].ResultData.DepositNumber)
                                    {
                                        item.IbanNumber = getCardPansOfAccountNumbersStartResponseModel.ResultData[i].ResultData.IbanNumber;
                                    }
                                });
                            }
                            else
                            {
                                responseModel.CardPANsOfAccountNumbers.Add(new CardPansOfAccountNumber
                                {
                                    IbanNumber = inputRequestModel.Ibans[i],
                                    CardPANs = new List<string>()
                                });
                            }
                        }

                        foreach (var iban in inputRequestModel.Ibans)
                        {
                            if (!responseModel.CardPANsOfAccountNumbers.Any(item => item.IbanNumber == iban))
                            {
                                responseModel.CardPANsOfAccountNumbers.Add(new CardPansOfAccountNumber
                                {
                                    IbanNumber = iban,
                                    CardPANs = new List<string>()
                                });
                            }
                        }

                    }
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else
                {
                    message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                    if (!string.IsNullOrEmpty(responseModel.Message))
                    {
                        message.FaMessage = responseModel.Message;
                    }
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