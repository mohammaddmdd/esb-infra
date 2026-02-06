using Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Helpers;
using Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models;
using Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Helpers.HeadersHelper;

//ESBEX-3954
namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CalculateHeaders(dispatcherMessage);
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

                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>() ?? throw new MediatorException("CbiLoanResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var customerInfos = (response.Body?.GetCustomerInfoByIDNoOnlyVCResponse?.GetCustomerInfoByIDNoOnlyVCResult?.CustomerInfoVC) ?? throw new MediatorException("CbiLoanCustomerInfoIsNull", (int)RsCodeType.InvalidServerResponse);
                
                var message = await requestManager.GetResultMessageByRsCode(customerInfos.AnyNotNull() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.RecordNotFoundGeneral);                

                var result = Result.Create(message, customerInfos.ToList());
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
                { MediatorConst.SoapActionKey,CommonHelper.GetConfig(dispatcherMessage,MediatorConst.SoapAction) }
            };
            var auth = $"{CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username)}:{CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password)}";
            var authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            headersDictionary.Add(MediatorConst.Authorization, authBasic);

            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
