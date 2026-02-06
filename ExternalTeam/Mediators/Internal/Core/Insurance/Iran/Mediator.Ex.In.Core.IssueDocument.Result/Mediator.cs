using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.Core.IssueDocument.Result.Helpers;
using Mediator.Ex.In.Core.IssueDocument.Result.Models;
using Mediator.Ex.In.Core.IssueDocument.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

//ESBEX-2934
namespace Mediator.Ex.In.Core.IssueDocument.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var issueDocumentInputRequest = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.IssueDocument}")?.JsonDeserialize<IssueDocumentInputRequest>()) ?? throw new MediatorException("IssueDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);
                var installmentInquiryInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.InstallmentInquiryMediator}")?.JsonDeserialize<InstallmentInquiryInputRequest>();

                if (!issueDocumentInputRequest.IsSuccess)
                    dispatcherMessage.EndPointResponse = issueDocumentInputRequest.ToSafeJson();
                else
                {
                    var bankCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BankCode);
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var result = EsbResult.Create(message, installmentInquiryInputRequest, inputRequest, issueDocumentInputRequest, bankCode);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}