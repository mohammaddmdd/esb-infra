using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.In.Core.InquiaryFinalTrxStatus.Request.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.In.Core.InquiaryFinalTrxStatus.Request.Shared;
using System.Linq;


namespace Mediator.In.Core.InquiaryFinalTrxStatus.Request

{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transactionResult = dispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();

                if (transactionResult == null || !transactionResult.IsSuccess)
                    SetMediatorIndexToLastStep(dispatcherMessage);
                else
                {
                    var result = transactionResult.ResultData;
                    var realType = dispatcherMessage.GetExtraValue<string>("TransactionKind");
                    switch (result.TransactionStatus)
                    {
                        case TransactionState.InProgress:
                            dispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.InProgress);
                            var hasStatic = dispatcherMessage.StaticValues.TryGetValue(Consts.ValidClient, out var isValidClient);
                            if (hasStatic && isValidClient.ToSafeBool())
                            {
                                switch (transactionResult.ResultData.TransactionKind)
                                {
                                    case TransactionKind.Satna:
                                        GotoSatnaStep(dispatcherMessage,"Satna", transactionResult.ResultData.TransactionKind);
                                        break;
                                    case TransactionKind.Paya:
                                        dispatcherMessage.SetExtraValue("CommingFromInquiry", true);
                                        GotoPayaStep(dispatcherMessage, "Paya");
                                        break;
                                    case TransactionKind.IssueDocument:
                                    case TransactionKind.LoanSettlement:
                                        {
                                            GotoIssueDocumentStep(dispatcherMessage, "IssueDocument");
                                            break; 
                                        }
                                    case TransactionKind.CompleteSettlement:
                                        {
                                          
                                            if (!string.IsNullOrEmpty(realType) && realType == "Satna")
                                            GotoSatnaStep(dispatcherMessage, "PodSatna");
                                            else if(!string.IsNullOrEmpty(realType) && realType == "Paya")
                                            GotoPayaStep(dispatcherMessage, "PodPaya");
                                            else if (!string.IsNullOrEmpty(realType) && realType == "IssueDocument")
                                                GotoIssueDocumentStep(dispatcherMessage, "PodIssueDocument");
                                            break;
                                        }
                                    case null:
                                        SetMediatorIndexToLastStep(dispatcherMessage);
                                        break;
                                    default:
                                        SetMediatorIndexToLastStep(dispatcherMessage);
                                        break;
                                }
                            }
                            else
                                SetMediatorIndexToLastStep(dispatcherMessage);
                            break;
                        case TransactionState.Reversing:
                            dispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.InProgress);
                            SetMediatorIndexToLastStep(dispatcherMessage);
                            break;
                        case TransactionState.Failed:
                        case TransactionState.Reversed:
                            dispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Failed);
                            SetMediatorIndexToLastStep(dispatcherMessage);
                            break;
                        case TransactionState.Success:
                        case TransactionState.Verified:
                        case TransactionState.VerifyPending:
                            dispatcherMessage.SetExtraValue("CommingFromInquiry", true);
                            dispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);
                            if (result.TransactionKind == TransactionKind.Satna || result.TransactionKind == TransactionKind.SatnaB2C)
                                GotoSatnaStep(dispatcherMessage, "Satna", result.TransactionKind);
                            else if (result.TransactionKind == TransactionKind.IssueDocument)
                                GotoIssueDocumentStep(dispatcherMessage, "IssueDocument");
                             
                            else if (result.TransactionKind == TransactionKind.Paya)
                                GotoPayaStep(dispatcherMessage, "Paya");
                            else if(result.TransactionKind == TransactionKind.CompleteSettlement)
                            {
                                if (!string.IsNullOrEmpty(realType) && realType == "Satna")
                                    GotoSatnaStep(dispatcherMessage, "PodSatna");
                                else if (!string.IsNullOrEmpty(realType) && realType == "Paya")
                                    GotoPayaStep(dispatcherMessage, "PodPaya");
                                else if(!string.IsNullOrEmpty(realType) && realType == "IssueDocument")
                                {
                                    GotoIssueDocumentStep(dispatcherMessage, "PodIssueDocument");
                                }
                            }
                            else
                                SetMediatorIndexToLastStep(dispatcherMessage);
                            break;

                        default:
                            dispatcherMessage.SetExtraValue("TransactionStatus", result.TransactionStatus);
                            SetMediatorIndexToLastStep(dispatcherMessage);
                            break;
                    }

                }
                dispatcherMessage.DbRequest = null;
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }

        private static void GotoSatnaStep(DispatcherMessage dispatcherMessage,string type, TransactionKind? transactionKind = null)
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

            if (type == "PodSatna")
            {
                var podInputModel = new SatnaInputRequestModel()
                {
                    Offset = 0,
                    Size = 1,
                    PodTransactionId = inputRequest.TransactionId
                };
                dispatcherMessage.BodyBytes = podInputModel.ToJson().ConvertToBytes();
               
            }
           else if(type == "Satna")
            {
                var satnaInputModel = new SatnaInputRequestModel()
                {
                    RequestFromDate = inputRequest.FromDate,
                    RequestToDate = inputRequest.ToDate,
                    TransactionId = inputRequest.TransactionId,
                    TypeId = transactionKind == TransactionKind.SatnaB2C ? "b2c" : null
                };
                dispatcherMessage.BodyBytes = satnaInputModel.ToJson().ConvertToBytes();
            }
            dispatcherMessage.SetExtraValue("ServiceCallName", "Satna");
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(Consts.InquiryTransactionStep);

        }

        private static void GotoPayaStep(DispatcherMessage dispatcherMessage, string type)
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

            if (type == "PodPaya")
            {
                var podInputModel = new PayaInputRequestModel()
                {
                    Offset = 0,
                    Size = 1,
                    PodTransactionId = inputRequest.TransactionId,
                   
                };
                dispatcherMessage.BodyBytes = podInputModel.ToJson().ConvertToBytes();

            }
            else if (type == "Paya")
            {
                var payaInputModel = new PayaInputRequestModel()
                {
                    TransactionId = inputRequest.TransactionId,
                    FromDate = inputRequest.FromDate,
                    ToDate = inputRequest.ToDate,
                };
                dispatcherMessage.BodyBytes = payaInputModel.ToJson().ConvertToBytes();

            }
            dispatcherMessage.SetExtraValue("ServiceCallName", "Paya");
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(Consts.InquiryTransactionStep);

        }

        private static void GotoIssueDocumentStep(DispatcherMessage dispatcherMessage, string type)
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

            if (type == "PodIssueDocument")
            {
                var podInputModel = new PayaInputRequestModel()
                {
                    Offset = 0,
                    Size = 1,
                    PodTransactionId = inputRequest.TransactionId,

                };
                dispatcherMessage.BodyBytes = podInputModel.ToJson().ConvertToBytes();

            }
            else if (type == "IssueDocument")
            {
                var payaInputModel = new PayaInputRequestModel()
                {
                    TransactionId = inputRequest.TransactionId,
                };
                dispatcherMessage.BodyBytes = payaInputModel.ToJson().ConvertToBytes();

            }
            dispatcherMessage.SetExtraValue("ServiceCallName", "IssueDocument");
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(Consts.InquiryTransactionStep);

        }

        private void SetMediatorIndexToLastStep(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(Consts.LastStepMediator);
        }
    }
}
