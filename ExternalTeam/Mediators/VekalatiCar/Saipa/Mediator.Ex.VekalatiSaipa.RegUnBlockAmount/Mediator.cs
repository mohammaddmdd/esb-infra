using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.VekalatiSaipa.RegUnBlockAmount.Models;
using Mediator.Ex.VekalatiSaipa.RegUnBlockAmount.Helpers;
using Mediator.Ex.VekalatiSaipa.RegUnBlockAmount.Shared;

//ESBEX-3805
namespace Mediator.Ex.VekalatiSaipa.RegUnBlockAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var carToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaipaToken);
                var body = dispatcherMessage.BodyBytes.ConvertToString();

                if (string.IsNullOrEmpty(body))
                    throw new MediatorException("InputEmpty", 1038);

                logger.LogInformation($"Body:{body}");

                var inputRequest = body.StartsWith("[")
                        ? (body.JsonDeserialize<List<InputRequest>>()).FirstOrDefault()
                        : body.JsonDeserialize<InputRequest>();

                inputRequest.Validate();

                var outputRequest = OutputRequest.Create(inputRequest);
                CalculateHeaders(dispatcherMessage, carToken);
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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
                var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? 1 : 4129);

                if (message.RsCode != 1)
                {
                    var successList = new List<string>() { "کدملیقبلادریافت" };
                    if (dispatcherMessage.ApiOptions.TryGetValue("Saipa-RegUnBlock-SuccessMessage", out var successMessage) && !string.IsNullOrEmpty(successMessage))
                        successList = ToPersianString(successMessage).Replace(" ", string.Empty).SplitString(";").ToList();

                    try
                    {
                        Response response;
                        if (dispatcherMessage.EndPointResponse.Contains("\\"))
                            response = dispatcherMessage.EndPointResponse.Replace("\\", string.Empty).JsonDeserialize<Response>() ?? throw new MediatorException("VekalatiSaipaTokenResponseNull", 4129);
                        else
                            response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("VekalatiSaipaTokenResponseNull", 4129);

                        if (successList.Any(a => a.Contains(ToPersianString(response.Message).Replace(" ", string.Empty))))
                            message = await requestManager.GetResultMessageByRsCode(1);
                        else
                            message.FaMessage = response.Message;

                        if (!string.IsNullOrEmpty(response.Message))
                            message.FaMessage = response.Message;
                    }
                    catch (Exception e)
                    {
                        var msg = ToPersianString(dispatcherMessage.EndPointResponse).Replace("\\", string.Empty).Replace("\"", string.Empty).Replace(" ", string.Empty);

                        foreach (var item in successList)
                        {
                            if (msg.Contains(item, StringComparison.InvariantCultureIgnoreCase))
                            {
                                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                                message = await requestManager.GetResultMessageByRsCode(1);
                                break;
                            }
                            else
                            {
                                logger.MediatorOutFlowData($"msg: {msg} - item: {item}");
                                message.FaMessage = dispatcherMessage.EndPointResponse;
                            }
                        }
                    }
                }

                var result = Result.Create(message);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string carToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, carToken },
                { MediatorConst.ContentType, MediatorConst.JsonContentType}
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private string ToPersianString(string text)
        {
            var dic = new Dictionary<string, string>() {

                { "ك", "ک" },
                { "ى", "ی" },
                { "ي", "ی" }
            };

            foreach (var item in dic)
                text = text.Replace(item.Key, item.Value);

            return text;
        }

        #endregion
    }
}
