using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.SatnaTransferRequest.Start.Models;
using Mediator.Shaparak.SatnaTransferRequest.Start.Shared;
using Mediator.Shaparak.SatnaTransferRequest.Start.Helpers;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.SatnaTransferRequest.Start.Models.SubModels;

namespace Mediator.Shaparak.SatnaTransferRequest.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                
                if (!string.IsNullOrWhiteSpace(inputRequest.TransferType) && int.TryParse(inputRequest.TransferType, out int intTransferType) && Enum.IsDefined(typeof(TransferType), intTransferType) && inputRequest.TransferType != ((int)TransferType.RTGS).ToString())
                    SetSkip(dispatcherMessage);
                else
                {
                    
                    dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.PardakhtYariIbans, out var ibans);
                    var pardakhtYariIbans = ibans?.SplitString(",").ToList();
                    var errorList = Validations(dispatcherMessage, inputRequest, body);

                    dispatcherMessage.SetExtraValue(MediatorConst.ShaparakTrackingNumber, inputRequest.TrackingNumber);
                    var registrationDate = CommonHelper.GetTotalMillisecondTransactionDate(dispatcherMessage.RequestResponse.RequestDateTime.ToUniversalTime());

                    var regiterDate = dispatcherMessage.RequestResponse.RequestDateTime;
                    dispatcherMessage.SetExtraValue(MediatorConst.ShaparakRegistrationDate, registrationDate);

                    await GenerateTransactionId(dispatcherMessage, requestManager, errorList, inputRequest, dispatcherMessage.RequestResponse.RequestDateTime, regiterDate, pardakhtYariIbans);

                    if (errorList is null || !errorList.Any() || errorList.Any(x => x.extraData != "trackingNumber"))
                    {
                        CreateTransaction(dispatcherMessage, errorList, inputRequest, regiterDate);
                        dispatcherMessage.SetExtraValue(MediatorConst.IsShaparakRequest, true);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }

        #region PRIVATE METHODS

        private static async Task GenerateTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, List<Error> errorList, InputRequest inputRequest, DateTime RegDate, DateTime? registrationDate, List<string> pardakhtYariIbans = null)
        {
            if (errorList != null && errorList.Any())
            {
                if (!errorList.Any(x => x.extraData.Contains("trackingNumber")))
                {
                    var (IsSuccess, trxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, inputRequest.TrackingNumber);
                    inputRequest.TransactionId = trxId;
                    if (IsSuccess)
                    {
                        var getTran = await dispatcherMessage.GetTransactionId(transactionId: trxId, insertDateTime: RegDate);

                        if (!getTran.IsSuccess)
                        {
                            if (getTran.RsCode == (int)RsCodeType.DuplicateTransactionId)
                                errorList.Add(Error.Set(3, "Data is duplicate", $"trackingNumber"));
                            else if (getTran.RsCode == (int)RsCodeType.UnknownError)
                                throw new MediatorException("Error in create the transaction", (int)RsCodeType.UnknownError);
                        }
                    }
                    else
                        throw new MediatorException("Error in transactionId creation", (int)RsCodeType.UnknownError);
                }

                SetUnsuccessResult(dispatcherMessage, inputRequest, errorList);
            }
            else
            {
                var (isSuccess, trxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, inputRequest.TrackingNumber);
                inputRequest.TransactionId = trxId;

                if (isSuccess)
                {
                    var getTran = await dispatcherMessage.GetTransactionId(transactionId: trxId, insertDateTime: RegDate);
                    if (!getTran.IsSuccess)
                    {
                        if (getTran.RsCode == (int)RsCodeType.DuplicateTransactionId)
                            errorList.Add(Error.Set(3, "Data is duplicate", "trackingNumber"));
                        else if (getTran.RsCode == (int)RsCodeType.UnknownError)
                            throw new MediatorException("Error in create the transaction", (int)RsCodeType.UnknownError);

                        SetUnsuccessResult(dispatcherMessage, inputRequest, errorList);
                    }
                    else
                    {
                        var transferReqDescriptionOption = dispatcherMessage.ApiOptions[MediatorConst.SatnaTransferRequestDescription];
                        var skipCharRegex = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SkipCharRegex);

                        var outputRequest = OutputRequest.Create(inputRequest, skipCharRegex, transferReqDescriptionOption, "LMAP", true, registrationDate);
                        dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.SatnaTransferRequest}", outputRequest.ToSafeJson());

                        if (pardakhtYariIbans != null && pardakhtYariIbans.Any() && pardakhtYariIbans.Contains(inputRequest.SourceIban))
                            dispatcherMessage.MediatorIndex = 3;
                        else
                        {
                            var getAccountInfoLightModel = GetAccountInfoLight.Create(inputRequest.SourceIban);
                            dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.ProxySelfCall}", getAccountInfoLightModel.ToSafeJson());
                        }
                        dispatcherMessage.SetExtraValue(MediatorConst.ShaparakReferenceNumber, inputRequest.ReferenceNumber);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
                else
                    throw new MediatorException("Error in transactionId creation", (int)RsCodeType.UnknownError);
            }
        }

        private static void CreateTransaction(DispatcherMessage dispatcherMessage, List<Error> errorList, InputRequest inputRequest, DateTime? registrationDate)
        {
            DateTime? activationTime = null;

            if (!errorList.Any())
            {
                activationTime = !string.IsNullOrWhiteSpace(inputRequest.TransactionDate) ?
                new DateTime(1970, 1, 1).AddMilliseconds(inputRequest.TransactionDate.ToSafeDouble()).ToLocalTime() :
                DateTime.Now;
            }
            var payaTransaction = SatnaTransactionData.Create(inputRequest, errorList, activationTime, string.Empty, registrationDate);
            dispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, payaTransaction, TransactionKind.Satna));
        }

        private static List<Error> Validations(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string body)
        {
            var errorList = new List<Error>();

            var expectedParameters = new Dictionary<string, string>
                {
                    {"sourceIban", "String"},
                    {"transferType","Int64"},
                    {"transactionDate","Int64"},
                    {"referenceNumber","String"},
                    {"trackingNumber","String"},
                    {"amount","Int64"},
                    {"destinationIban","String"},
                    {"ownerName","String"},
                    {"ownerNationalId","String"},
                    {"description","String"}
                };

            var inputRequestParameters = body.ToSafeString().JsonDeserialize<Dictionary<string, object>>();

            var missedMandatoryFields = expectedParameters.Keys.Except(inputRequestParameters.Keys).ToList().Where(x => x != "referenceNumber" && x != "description" && x != "transactionDate").ToList();

            if (missedMandatoryFields != null && missedMandatoryFields.Any())
            {
                missedMandatoryFields
               .ForEach(x =>
               {
                   var errorItem = Error.Set(1, "The required parameter hasn't been entered", $"{x}");
                   errorList.Add(errorItem);
               });
            }
            else
            {
                var apiOptions = dispatcherMessage.ApiOptions;
                var sourceBankId = apiOptions[MediatorConst.BankId];
                
                errorList = inputRequest.Validate(sourceBankId);
            }

            return errorList;
        }

        private static void SetUnsuccessResult(DispatcherMessage dispatcherMessage, InputRequest inputRequest, List<Error> errorList)
        {
            var shaparakRegistrationDate = dispatcherMessage.GetExtraValue<long>(MediatorConst.ShaparakRegistrationDate);
            var result = Result.Set(errorList, inputRequest.TrackingNumber, shaparakRegistrationDate, 3);
            var resultList = new List<Result>() { result };
            dispatcherMessage.EndPointResponse = resultList.ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
        }

        private static void SetSkip(DispatcherMessage dispatcherMessage)
        {
            var resultList = new List<Result>() { };
            dispatcherMessage.EndPointResponse = resultList.ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
        }

        #endregion
    }
}