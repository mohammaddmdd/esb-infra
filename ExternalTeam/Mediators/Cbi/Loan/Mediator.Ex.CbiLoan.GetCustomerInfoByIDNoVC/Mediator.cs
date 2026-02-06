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
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC.Models;
using Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC.Helpers;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeader(dispatcherMessage);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "text/xml;charset=UTF-8";
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("CbiLoanServiceHasError", 4129);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("CbiLoanResponseIsEmpty", 4129);

                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.GetCustomerInfoByIDNoVCResponse?.GetCustomerInfoByIDNoVCResult;
                if (response == null)
                    throw new MediatorException("CbiLoanResponseIsNull", 4129);

                var message = await requestManager.GetResultMessageByRsCode(1);
                var result = Result.Set(message, response);

                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var headers = new Dictionary<string, string>
            {
                { "SOAPAction", "http://tempuri.org/IVEBankServices/GetCustomerInfoByIDNoVC" }
            };

            var auth = $"{dispatcherMessage.ApiOptions["Ex-CbiLoan-UserName"]}:{dispatcherMessage.ApiOptions["Ex-CbiLoan-Password"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            headers.Add("Authorization", authBasic);
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        #endregion
    }
}
