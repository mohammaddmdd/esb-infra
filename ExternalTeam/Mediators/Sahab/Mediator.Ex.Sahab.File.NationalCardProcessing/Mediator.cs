using Mediator.Ex.Sahab.File.NationalCardProcessing.Helpers;
using Mediator.Ex.Sahab.File.NationalCardProcessing.Models;
using Mediator.Ex.Sahab.File.NationalCardProcessing.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Sahab.File.NationalCardProcessing
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.MultipartContents == null || !dispatcherMessage.MultipartContents.Any())
                    throw new MediatorException("MultipartContentsNull", (int)RsCodeType.WrongInputParameters);

                var sb = new StringBuilder();
                foreach (var item in dispatcherMessage.MultipartContents.Where(w => w.Value.PropType == MultipartPropType.Text))
                    sb.AppendLine($"key:{item.Key} - val:{item.Value.ContentString}");
                logger.MediatorInFlowData(sb.Length != 0 ? sb.ToString() : "Input Empty");

                var inputRequest = InputRequest.Set(dispatcherMessage.MultipartContents);

                var output = OutputRequest.Create(inputRequest);

                var headersDictionary = new Dictionary<string, string>()
                {
                    { MediatorConst.GatewayToken, dispatcherMessage.ApiOptions[MediatorConst.GatewayTokenConfigKey] },
                    { MediatorConst.GatewaySystem, dispatcherMessage.ApiOptions[MediatorConst.GatewaySystemConfigKey]},
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);

                dispatcherMessage.MultipartContents = output;
                dispatcherMessage.ContentType = MediatorConst.ContentType;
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result=null;
                if (string.IsNullOrEmpty(response.Data?.Error) && response.Data?.Status?.ToLower() == MediatorConst.SuccessStatus)
                {
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
                    List<ErrorItem> errorList = null;
                    if (!string.IsNullOrEmpty(response.Data?.Error))
                    {
                        message.FaMessage = response.Data.Error;
                    }
                    else if (!string.IsNullOrEmpty(response.Data?.AdditionalInfo?.Error))
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        var param = response.Data?.AdditionalInfo?.Error?.SplitString(" ")[0];
                        errorList = new List<ErrorItem>
                        {
                            new ErrorItem(){
                                Code=(int)RsCodeType.RequiredParameterIsNotEntered,
                                ParamName=param,
                                ParamPath=param,
                                Desc=response.Data?.AdditionalInfo?.Error
                                }
                        };
                    }
                    else if (!string.IsNullOrEmpty(response.Data?.Message?.Fa))
                        message.FaMessage = response.Data?.Message?.Fa;

                    result = Result.Create(message, response);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
