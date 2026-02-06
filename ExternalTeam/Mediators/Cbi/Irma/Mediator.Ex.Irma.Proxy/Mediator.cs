using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Irma.Proxy.Models;
using Mediator.Ex.Irma.Proxy.Shares;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2603
namespace Mediator.Ex.Irma.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var maxRowCount = dispatcherMessage.ApiOptions[MediatorConst.MaxRowCount].ToSafeInt();

                var endpoint = string.Empty;
                switch (inputRequest.TableName)
                {
                    case MediatorConst.BaseTerminal:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseTerminal is null || !inputRequest.ATMTableInfo.BaseTerminal.Any())
                                GenerateErrorList(MediatorConst.BaseTerminal);

                            if (inputRequest.ATMTableInfo.BaseTerminal.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseTerminal, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseTerminalStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseNetwork:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseNetwork is null || !inputRequest.ATMTableInfo.BaseNetwork.Any())
                                GenerateErrorList(MediatorConst.BaseNetwork);

                            if (inputRequest.ATMTableInfo.BaseNetwork.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseNetwork, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseNetworkStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseSoftware:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseSoftware is null || !inputRequest.ATMTableInfo.BaseSoftware.Any())
                                GenerateErrorList(MediatorConst.BaseSoftware);

                            if (inputRequest.ATMTableInfo.BaseSoftware.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseSoftware, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseSoftwareStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseCustomer:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseCustomer is null || !inputRequest.ATMTableInfo.BaseCustomer.Any())
                                GenerateErrorList(MediatorConst.BaseCustomer);

                            if (inputRequest.ATMTableInfo.BaseCustomer.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseCustomer, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseCustomerStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseCustomerDetail:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseCustomerDetail is null || !inputRequest.ATMTableInfo.BaseCustomerDetail.Any())
                                GenerateErrorList(MediatorConst.BaseCustomerDetail);

                            if (inputRequest.ATMTableInfo.BaseCustomerDetail.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseCustomerDetail, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseCustomerDetailStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseLocation:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseLocation is null || !inputRequest.ATMTableInfo.BaseLocation.Any())
                                GenerateErrorList(MediatorConst.BaseLocation);

                            if (inputRequest.ATMTableInfo.BaseLocation.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseLocation, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseLocationStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseAgent:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseAgent is null || !inputRequest.ATMTableInfo.BaseAgent.Any())
                                GenerateErrorList(MediatorConst.BaseAgent);

                            if (inputRequest.ATMTableInfo.BaseAgent.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseAgent, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseAgentStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseAgentComponent:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseAgentComponent is null || !inputRequest.ATMTableInfo.BaseAgentComponent.Any())
                                GenerateErrorList(MediatorConst.BaseAgentComponent);

                            if (inputRequest.ATMTableInfo.BaseAgentComponent.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseAgentComponent, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseAgentComponentStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseAgentCustomer:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseAgentCustomer is null || !inputRequest.ATMTableInfo.BaseAgentCustomer.Any())
                                GenerateErrorList(MediatorConst.BaseAgentCustomer);

                            if (inputRequest.ATMTableInfo.BaseAgentCustomer.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseAgentCustomer, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseAgentCustomerStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseAgentServiceStatus:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseAgentServiceStatus is null || !inputRequest.ATMTableInfo.BaseAgentServiceStatus.Any())
                                GenerateErrorList(MediatorConst.BaseAgentServiceStatus);

                            if (inputRequest.ATMTableInfo.BaseAgentServiceStatus.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseAgentServiceStatus, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseAgentServiceStatusStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.BaseAgentStatus:
                        {
                            if (inputRequest?.ATMTableInfo?.BaseAgentStatus is null || !inputRequest.ATMTableInfo.BaseAgentStatus.Any())
                                GenerateErrorList(MediatorConst.BaseAgentStatus);

                            if (inputRequest.ATMTableInfo.BaseAgentStatus.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.BaseAgentStatus, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("BaseAgentStatusStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.CassetteCassette:
                        {
                            if (inputRequest?.ATMTableInfo?.CassetteCassette is null || !inputRequest.ATMTableInfo.CassetteCassette.Any())
                                GenerateErrorList(MediatorConst.CassetteCassette);

                            if (inputRequest.ATMTableInfo.CassetteCassette.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.CassetteCassette, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("CassetteCassetteStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.CassetteCassetteInfo:
                        {
                            if (inputRequest?.ATMTableInfo?.CassetteCassetteInfo is null || !inputRequest.ATMTableInfo.CassetteCassetteInfo.Any())
                                GenerateErrorList(MediatorConst.CassetteCassetteInfo);

                            if (inputRequest.ATMTableInfo.CassetteCassetteInfo.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.CassetteCassetteInfo, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("CassetteCassetteInfoStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.ConfSFConfiguration:
                        {
                            if (inputRequest?.ATMTableInfo?.ConfSFConfiguration is null || !inputRequest.ATMTableInfo.ConfSFConfiguration.Any())
                                GenerateErrorList(MediatorConst.ConfSFConfiguration);

                            if (inputRequest.ATMTableInfo.ConfSFConfiguration.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.ConfSFConfiguration, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("ConfSFConfigurationStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.EventLastPayment:
                        {
                            if (inputRequest?.ATMTableInfo?.EventLastPayment is null || !inputRequest.ATMTableInfo.EventLastPayment.Any())
                                GenerateErrorList(MediatorConst.EventLastPayment);

                            if (inputRequest.ATMTableInfo.EventLastPayment.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.EventLastPayment, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("EventLastPaymentStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.Problem:
                        {
                            if (inputRequest?.ATMTableInfo?.Problem is null || !inputRequest.ATMTableInfo.Problem.Any())
                                GenerateErrorList(MediatorConst.Problem);

                            if (inputRequest.ATMTableInfo.Problem.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.Problem, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("ProblemStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    case MediatorConst.RepTrapTransactionData:
                        {
                            if (inputRequest?.ATMTableInfo?.RepTrapTransactionData is null || !inputRequest.ATMTableInfo.RepTrapTransactionData.Any())
                                GenerateErrorList(MediatorConst.RepTrapTransactionData);

                            if (inputRequest.ATMTableInfo.RepTrapTransactionData.Count > maxRowCount)
                                throw new MediatorException("InvalidRowCount", (int)RsCodeType.InavlidJsonRows);

                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.RepTrapTransactionData, out string value) && !string.IsNullOrWhiteSpace(value))
                                endpoint = value;
                            else
                                throw new MediatorException("RepTrapTransactionDataStaticNotExist", (int)RsCodeType.WrongInputParameters);

                            break;
                        }
                    default:
                        throw new MediatorException("InvalidTableName", (int)RsCodeType.WrongInputParameters);
                }

                dispatcherMessage.SetEndPoint(endpoint, true);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("error", (int)RsCodeType.InvalidServerResponse);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private static void GenerateErrorList(string tableName)
        {
            var error = new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = tableName, ParamPath = $"ATMTableInfo.{tableName}" };
            throw new MediatorException($"InvalidTableName{tableName}", (int)RsCodeType.WrongInputParameters, new List<ErrorItem>() { error });
        }
        #endregion
    }
}