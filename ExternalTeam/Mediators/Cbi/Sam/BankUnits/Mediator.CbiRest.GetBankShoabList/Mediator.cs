using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.CbiRest.GetBankShoabList.Models;
using Mediator.CbiRest.GetBankShoabList.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CbiRest.GetBankShoabList
{
    public class Mediator : IMediator
    {
        private const string SOAPActionURL = "http://tempuri.org/IBankUnitsService/GetBankShoabList";
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                AddRequestHeaders(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
	            <soapenv:Header/>
	            <soapenv:Body>
		            <tem:GetBankShoabList/>
	            </soapenv:Body>
                </soapenv:Envelope>".ConvertToBytes();
                dispatcherMessage.ContentType = BankShoabConst.XMLContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var rsCode = response.Body?.GetBankShoabListResponse == null
                    ? (int)ResultCodeType.OperationFailedProblem
                    : (int)ResultCodeType.SuccessResult;

                message = await requestManager.GetResultMessageByRsCode(rsCode);
                dispatcherMessage.EndPointResponse = ResultModel.Set(response.Body, message).ToSafeJson();
                dispatcherMessage.ContentType = BankShoabConst.ContentType;
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);                
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }

        #region Private methods


        private void AddRequestHeaders(DispatcherMessage dispatcherMessage)
        {
            var samUsername = dispatcherMessage.ApiOptions[BankShoabConst.Username];
            var samPassword = dispatcherMessage.ApiOptions[BankShoabConst.Password];
            var auth = $"{samUsername}:{samPassword}";


            if (!dispatcherMessage.RequestHeaders.ContainsKey(BankShoabConst.SOAPAction))
                dispatcherMessage.RequestHeaders.Add(BankShoabConst.SOAPAction, new[] { SOAPActionURL });
            else
                dispatcherMessage.RequestHeaders[BankShoabConst.SOAPAction] = new[] { SOAPActionURL };


            if (!dispatcherMessage.RequestHeaders.ContainsKey(BankShoabConst.Authorization))
                dispatcherMessage.RequestHeaders.Add(BankShoabConst.Authorization, new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders[BankShoabConst.Authorization] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };

        }

        #endregion
    }
}
