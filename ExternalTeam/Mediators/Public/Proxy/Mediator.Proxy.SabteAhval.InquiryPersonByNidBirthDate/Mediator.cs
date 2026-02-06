using Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Shared;
using Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

//ESBEX-2855, 3380
namespace Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.UnknownError);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadUri, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.GsbUri, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.TosanPgsbUri, StringComparison.OrdinalIgnoreCase)
                   )
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.UnknownError);
                    if (response.IsSuccess)
                    {
                        if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.BankName, out var bankName) &&
                            !string.IsNullOrWhiteSpace(bankName) && bankName.Equals(MediatorConst.Tourism, StringComparison.OrdinalIgnoreCase))
                            dispatcherMessage.EndPointResponse = TourismResult.Create(response).ToSafeJson();
                        else
                            dispatcherMessage.EndPointResponse = Result.Create(response).ToSafeJson();
                    }
                    else if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        response.RsCode = (int)RsCodeType.UnknownError;
                        var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                        response.Message = message.FaMessage;
                        dispatcherMessage.EndPointResponse = BaseResult.Create(response).ToSafeJson();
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
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}