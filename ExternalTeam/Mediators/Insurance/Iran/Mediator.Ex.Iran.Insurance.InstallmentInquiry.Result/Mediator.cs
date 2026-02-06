using Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models.SubModels;
using Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Helpers;
using Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models;
using Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

//ESBEX-2934, ESBEX-3502
namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var installmentInquiryinputRequest = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.InstallmentInquiryMediator}")?.JsonDeserialize<InstallmentInquiryInputRequest>()) ?? throw new MediatorException("InstallmentInquiryResponseIsNull", (int)RsCodeType.UnknownError);
                
                if (!installmentInquiryinputRequest.IsSuccess)
                    throw new MediatorException("InstallmentInquiryResponseIsUnsuccess", (int)RsCodeType.UnknownError);

                if (installmentInquiryinputRequest.ResultData is null)
                    throw new MediatorException("InstallmentInquiryResultDataIsNull", (int)RsCodeType.UnknownError);

                if (string.IsNullOrWhiteSpace(installmentInquiryinputRequest.ResultData.PaymentStatus))
                    throw new MediatorException("InstallmentInquiryPaymentStatusIsEmpty", (int)RsCodeType.UnknownError);

                if (installmentInquiryinputRequest.ResultData.PaymentStatus.ToSafeInt() != (int)ProviderRsCodeType.Paid)
                {
                    dispatcherMessage.EndPointResponse = installmentInquiryinputRequest.ToSafeJson();
                    dispatcherMessage.IsPreMediationStep = false;
                }
                else
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                    var documentTitle = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DocumentTitle);
                    var documentItemType = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DocumentItemType);
                    var comment = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Comment);
                    var depositAccountNumber = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DepositAccountNumber);

                    List<SystemMetaDataModel> debtorSystemMetaData = inputRequest.DebtorSystemMetaData;
                    List<SystemMetaDataModel> creditorSystemMetaData = inputRequest.CreditorSystemMetaData;

                    var documentItem = new List<DocumentItemModel>
                    {
                        DocumentItemModel.Create(true,inputRequest.AccountNumber,installmentInquiryinputRequest.ResultData.Amount.ToSafeDecimal(),comment,documentItemType, true, debtorSystemMetaData),
                        DocumentItemModel.Create(true,depositAccountNumber,installmentInquiryinputRequest.ResultData.Amount.ToSafeDecimal(),comment,documentItemType, false, creditorSystemMetaData)
                    };

                    var outputRequest = OutputRequest.Set(inputRequest.TransactionId, documentTitle, documentItem).ToSafeJson();
                   
                    dispatcherMessage.SetExtraValue(MediatorConst.IssueModel, outputRequest);
                    dispatcherMessage.IsPreMediationStep = true;
                    logger.LogInformation($"{MediatorConst.InstallmentInquiryResult}:{outputRequest}");
                }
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
    }
}