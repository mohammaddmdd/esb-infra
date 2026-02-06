using Mediator.In.Core.IsSelfTransfer.Models;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.IsSelfTransfer
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var resultMessage = dispatcherMessage.GetExtraValue<string>("resultMessage");
                var inputRequestModel = dispatcherMessage.Body.JsonDeserialize<InputRequestModel>();
                long accountOwnerType = 0;
                string nationalId = null;
                string legalId = null;
                string shebaId;
                if (!string.IsNullOrWhiteSpace(inputRequestModel.DestinationIban))
                {
                    shebaId = inputRequestModel.DestinationIban;
                }
                else if (!string.IsNullOrWhiteSpace(inputRequestModel.DestinationDepNum))
                {
                    shebaId = inputRequestModel.DestinationDepNum;
                }
                else
                {
                    shebaId = inputRequestModel.DestionationDepNum;
                }


                if (string.IsNullOrWhiteSpace(resultMessage))
                {
                    logger.LogInformation("POD Mode => Call Sayah Service.");
                    var nationalCode = string.IsNullOrWhiteSpace(inputRequestModel.NationalCode) ? inputRequestModel.SenderNationalCode : inputRequestModel.NationalCode;

                    switch (inputRequestModel.CustomerType.ToLower())
                    {
                        case "realcustomer":
                            accountOwnerType = 1;
                            nationalId = nationalCode;
                            break;

                        case "legalcustomer":
                            accountOwnerType = 2;
                            legalId = nationalCode;
                            break;

                        case "foreignrealcustomer":
                            accountOwnerType = 3;
                            nationalId = nationalCode;
                            break;

                        case "foreignlegalcustomer":
                            accountOwnerType = 4;
                            legalId = nationalCode;
                            break;

                        default:
                            {
                                throw new MediatorException("Invalid CustomerType", 0);
                            }
                    }
                }
                else
                {
                    var searchCustomerByNumberResponseModel = resultMessage.JsonDeserialize<SearchCustomerByNumberResponseModel>();
                    if (searchCustomerByNumberResponseModel.IsSuccess)
                    {
                        var resultData = searchCustomerByNumberResponseModel.ResultData;

                        switch (resultData.CustomerType.ToLower())
                        {
                            case "realcustomer":
                                accountOwnerType = 1;
                                nationalId = resultData.NationalCode;
                                break;

                            case "legalcustomer":
                                accountOwnerType = 2;
                                legalId = resultData.NationalCode;
                                break;

                            case "foreignrealcustomer":
                                accountOwnerType = 3;
                                nationalId = resultData.UniversalId;
                                break;

                            case "foreignlegalcustomer":
                                accountOwnerType = 4;
                                legalId = resultData.UniversalId;
                                break;

                            default:
                                {
                                    throw new MediatorException("Invalid CustomerType", 0);
                                }
                        }
                    }
                    else
                    {
                        logger.LogWarning($"The result of the service(SearchCustomerByNumber) was unsuccessful. Message: {searchCustomerByNumberResponseModel.Message}");
                    }
                }
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(accountOwnerType, nationalId, legalId, shebaId);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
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
    }
}
