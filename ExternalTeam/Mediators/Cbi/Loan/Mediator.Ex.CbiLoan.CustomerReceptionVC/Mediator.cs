using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.CbiLoan.CustomerReceptionVC.Models;
using Mediator.Ex.CbiLoan.CustomerReceptionVC.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Result = Mediator.Ex.CbiLoan.CustomerReceptionVC.Models.Result;
using HeaderHelper = Mediator.Ex.CbiLoan.CustomerReceptionVC.Helpers.HeaderHelper;

namespace Mediator.Ex.CbiLoan.CustomerReceptionVC
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaders(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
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
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("CbiLoanServiceHasError", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("CbiLoanResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                if (response is null)
                    throw new MediatorException("CbiLoanResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var customerReceptionVC = response.Body?.CustomerReceptionVCResponse?.CustomerReceptionVCResult;
                if (string.IsNullOrEmpty(customerReceptionVC))
                    throw new MediatorException("CbiLoanCustomerReceptionVCIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode(customerReceptionVC == "0" ? (int)RsCodeType.SuccessResult : (int)RsCodeType.FailedResponseFromServiceProvider);
                var result = Result.Create(message, customerReceptionVC);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.SoapActionKey, MediatorConst.SoapActionValue }
            };
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.Username]}:{dispatcherMessage.ApiOptions[MediatorConst.Password]}";
            var authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            headersDictionary.Add(MediatorConst.Authorization, authBasic);

            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion

    }
}
