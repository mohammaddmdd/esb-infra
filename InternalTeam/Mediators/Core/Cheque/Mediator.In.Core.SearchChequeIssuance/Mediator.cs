using Mediator.In.Core.SearchChequeIssuance.Models;
using Mediator.In.Core.SearchChequeIssuance.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.SearchChequeIssuance
{
    /// <summary>
    /// ESBDGT-265 , ESBDGT-354
    /// لیست درخواست های ثبت شده چک رمزدار
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.Username],
                                                                                                     dispatcherMessage.ApiOptions[Settings.Password],
                                                                                                     dispatcherMessage.ApiOptions[Settings.IP],
                                                                                                     dispatcherMessage.ApiOptions[Settings.CurrentBranch]);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResponse = null;
                Message message = null;
                CoreMessage coreMessage = null;
                Response response = null;
                GeneralVO generalVO = null;
                bool isRecordNotFound = false;

                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                if (deserializedResponse is Response)
                {
                    response = deserializedResponse;
                    var chequeIssuanceDto = response.ApiChequeIssuanceRequestVO?.Select(e => new ChequeIssuanceDto() { RsCode = e.RsCode, ErrorMessage = e.ErrorMessage }).FirstOrDefault();
                    coreMessage = CoreMessage.Create(chequeIssuanceDto?.RsCode.ToSafeString(), chequeIssuanceDto?.ErrorMessage.ToSafeString());

                    if (response.ApiChequeIssuanceRequestVO == null || !response.ApiChequeIssuanceRequestVO.Any())
                        isRecordNotFound = true;
                }
                else
                {
                    generalVO = deserializedResponse as GeneralVO;
                    coreMessage = CoreMessage.Create(generalVO.rsCode, generalVO.errorMessage);
                }

                message = isRecordNotFound ?
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound) :
                            message = await requestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, coreMessage.RsCode.ToSafeString());

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                {
                    message.FaMessage = string.IsNullOrEmpty(coreMessage?.ErrorMessage) ? message.FaMessage : coreMessage.ErrorMessage;
                    response = null;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, response, (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFound)).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
