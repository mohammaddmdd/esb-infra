using Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Helpers;
using Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                string mediatorNameSpace;
                if (DateHelper.IsFutureDate(inputRequestModel.ChequeDate))
                {
                    mediatorNameSpace = "Mediator.In.Core.InnerBankCashingForElectronicCheque";

                    logger.LogDebug("Mediator changed To: Mediator.In.Core.TransferSayadCheque"); 

                    if (inputRequestModel.ChequeType.IsNumeric())
                    {
                        inputRequestModel.ChequeTypeConvertToPhrase();
                    }

                    if (inputRequestModel.ChequeMedia.IsNumeric())
                    {
                        inputRequestModel.ChequeMediaConvertToPhrase();
                    }

                    var transferSayadChequeInputRequestModel = new TransferSayadChequeInputRequestModel
                    {
                        SayadId = inputRequestModel.SayadId,
                        ChequeNumber = inputRequestModel.ChequeNumber,
                        Amount = inputRequestModel.Amount,
                        ChequeDate = inputRequestModel.ChequeDate,
                        ChequeType = inputRequestModel.ChequeType,
                        ChequeMedia = inputRequestModel.ChequeMedia,
                        AcquireIban = inputRequestModel.AcquireIban,
                        AcquireDepositNumber = inputRequestModel.AcquireDepositNumber,
                        AcquireTransferMoney = inputRequestModel.AcquireTransferMoney,
                        CarrierNationalCode = inputRequestModel.CarrierNationalCode,
                        CarrierNationality = inputRequestModel.CarrierNationality,
                        CarrierLastName = inputRequestModel.CarrierLastName,
                        CarrierName = inputRequestModel.CarrierName,
                        RearImage = inputRequestModel.RearImage,
                        FrontImage = inputRequestModel.FrontImage,
                        Acquires = inputRequestModel.Acquires,
                        AcquireBranchCode = inputRequestModel.AcquireBranchCode,
                        CanBouncedCheque = inputRequestModel.CanBouncedCheque,
                        IsChequeSigned = inputRequestModel.IsChequeSigned
                    };

                    dispatcherMessage.BodyBytes = transferSayadChequeInputRequestModel.ToJson().ConvertToBytes();
                }
                else
                {
                    mediatorNameSpace = "Mediator.In.Core.TransferSayadCheque";
                    logger.LogDebug("Mediator changed To: Mediator.In.Core.InnerBankCashingForElectronicCheque");


                    if (inputRequestModel.BounceCheque == null)
                    {
                        throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "BounceCheque" } });
                    }
             
                    if (!inputRequestModel.ChequeType.IsNumeric())
                    {
                        inputRequestModel.ChequeTypeConvertToNumber();
                    }

                    if (!inputRequestModel.ChequeMedia.IsNumeric())
                    {
                        inputRequestModel.ChequeMediaConvertToNumber();
                    }

                    var innerBankCashingForElectronicChequeInputRequestModel = new InnerBankCashingForElectronicChequeInputRequestModel
                    {
                        SayadId = inputRequestModel.SayadId,
                        SerialNo = inputRequestModel.SerialNo,
                        FromIban = inputRequestModel.FromIban,
                        CashingAmount = inputRequestModel.Amount,
                        CashingDueDate = inputRequestModel.ChequeDate,
                        ChequeType = inputRequestModel.ChequeType.ToSafeInt(),
                        ChequeMedia = inputRequestModel.ChequeMedia.ToSafeInt(),
                        HolderShahabId = inputRequestModel.HolderShahabId,
                        HolderIdCode = inputRequestModel.HolderIdCode,
                        HolderIdentifierType = inputRequestModel.HolderIdentifierType,
                        HolderDepositNumber = inputRequestModel.AcquireIban,
                        BounceCheque = inputRequestModel.BounceCheque.Value,
                        CarrierShahabId = inputRequestModel.CarrierShahabId,
                        CarrierIdCode = inputRequestModel.CarrierNationalCode,
                        CarrierIdentifierType = inputRequestModel.CarrierIdentifierType
                    };
                    dispatcherMessage.BodyBytes = innerBankCashingForElectronicChequeInputRequestModel.ToJson().ConvertToBytes();
                }

                if (dispatcherMessage.MediatorNamespaces.Contains(mediatorNameSpace))
                {
                    var mediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(mediatorNameSpace);
                    dispatcherMessage.ModuleApiSteps[mediatorIndex].IsActive = false;
                }
                dispatcherMessage.IsPreMediationStep = true;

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