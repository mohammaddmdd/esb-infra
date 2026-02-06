using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SamaCheque.EstelmeCheque.Shared;
using Mediator.Ex.SamaCheque.EstelmeCheque.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SamaCheque.EstelmeCheque.Models.SubModels;
using HeaderHelper = Mediator.Ex.SamaCheque.EstelmeCheque.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-2840
//ESBEX-3047
namespace Mediator.Ex.SamaCheque.EstelmeCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            HeaderHelper.AddHeader(dispatcherMessage, MediatorConst.AcceptVersion, dispatcherMessage.ApiOptions[MediatorConst.AcceptVersionValue]);
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var validCustomerType = dispatcherMessage.ApiOptions[MediatorConst.ValidCustomerType].SplitString(",").ToList();
                var customerTypeMapping = dispatcherMessage.ApiOptions[MediatorConst.CustomerTypeMapping].SplitString(",").ToList();
                await inputRequest.Validate(requestManager, validCustomerType, customerTypeMapping);
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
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
                    throw new MediatorException("SamaChequeResponseIsEmpty", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response is null)
                    throw new MediatorException("SamaChequeResponseIsNull", (int)RsCodeType.UnknownError);

                var isPure = false;
                if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                    isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();

                if (isPure)
                {
                    var result = await CalculateEndPoint(dispatcherMessage, requestManager, response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    Result result;
                    var endPoint = await CalculateEndPoint(dispatcherMessage, requestManager, response);
                    var ZeroResultMapping = dispatcherMessage.ApiOptions[MediatorConst.ZeroResultMapping].SplitString(",").Where(x => x.ToSafeInt() == response.RsCode).ToList();

                    var esbRsCodeChenges = dispatcherMessage.ApiOptions[MediatorConst.EsbRsCodeChenges].SplitString(",").Where(x => x.SplitString(":")[0].ToSafeInt() == response.RsCode).FirstOrDefault();


                    if (ZeroResultMapping.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        result = Result.CreateSuccess(endPoint, message, 0);
                    }
                    else if (!string.IsNullOrWhiteSpace(esbRsCodeChenges))
                    {
                        var exceptionRsCodes = dispatcherMessage.ApiOptions[MediatorConst.ExceptionRsCodes].SplitString(",").ToList();
                        Message message;

                        if (response.ErrorList != null && response.ErrorList.Any() && exceptionRsCodes.Exists(x => x.ToSafeInt() == response.ErrorList.FirstOrDefault().Code))
                            message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                        else
                            message = await requestManager.GetResultMessageByRsCode(esbRsCodeChenges.SplitString(":")[1].ToSafeInt());

                        response.Message = message.FaMessage;
                        result = Result.Create(response, endPoint, message.RsCode);
                    }
                    else
                        result = Result.Create(response, endPoint, response.IsSuccess ? 1 : 0);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();

                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static async Task<EndPointResult> CalculateEndPoint(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response)
        {
            var ZeroResultMapping = dispatcherMessage.ApiOptions[MediatorConst.ZeroResultMapping].SplitString(",").Where(x => x.ToSafeInt() == response.RsCode).ToList();
            if (ZeroResultMapping.Any())
                return EndPointResult.Create(((int)RsCodeType.UnknownError).ToString(), string.Empty, false, 0);

            var rscode = "600";
            var msg = string.Empty;
            var errorCodeMapping = dispatcherMessage.ApiOptions[MediatorConst.ErrorMapping].SplitString(",");

            var mapping = errorCodeMapping.FirstOrDefault(x => x.SplitString("=")[0].ToSafeInt() == response.RsCode || (response.ErrorList != null && response.ErrorList.Any() && response.ErrorList.FirstOrDefault().Code == x.SplitString("=")[0].ToSafeInt()));

            if (!string.IsNullOrWhiteSpace(mapping))
            {
                var errorItem = mapping.SplitString("=")[1].SplitString(":");
                rscode = errorItem[0];
                msg = (await requestManager.GetResultMessageByRsCode(errorItem[1].ToSafeInt())).FaMessage;
            }
            else
                msg = (await requestManager.GetThirdPartyResultMessages("samat", "600")).FaMessage;

            return EndPointResult.Create(response, msg, rscode);
        }
        #endregion
    }
}
