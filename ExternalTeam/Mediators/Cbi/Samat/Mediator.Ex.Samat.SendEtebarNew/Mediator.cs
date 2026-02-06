using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Samat.SendEtebarNew.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Samat.SendEtebarNew.Helpers;

namespace Mediator.Ex.Samat.SendEtebarNew
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                InputRequest inputRequest = null;
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrWhiteSpace(body))
                    inputRequest = body.JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(body, inputRequest);

                CalculateHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "text/xml;charset=UTF-8";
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SamatResponseIsEmpty", 4129);

                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.SendEtebarNewResponse?.SendEtebarNewResult;
                if (response == null)
                    throw new MediatorException("SamatResponseIsNull", 4129);

                var isPure = true;
                if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                    isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();

                var rsCode = !response.HasError.ToSafeBool() ? 1 : 0;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                IResult result;
                if (isPure)
                {
                    if (!dispatcherMessage.StaticValues.TryGetValue("Ex-Samat-IsObjectResult", out var isObject))
                        isObject = "false";

                    if (response.Errors?.Error != null && response.Errors.Error.Count == 1 && isObject.ToSafeBool())
                        result = PureObjectResult.Set(response);
                    else
                        result = PureArrayResult.Set(response);
                }
                else
                {
                    var errorList = response.HasError.ToSafeBool() ? await GenerateErrorList(message, requestManager, response) : null;
                    result = Result.Set(message, response, errorList);
                }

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
                { "SOAPAction", "http://tempuri.org/ISamatService/SendEtebarNew" }
            };

            var auth = $"{dispatcherMessage.ApiOptions["SamatUsername"]}:{dispatcherMessage.ApiOptions["SamatPassword"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            headers.Add("Authorization", authBasic);
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                "Customer",
                "Customer.CustomerType",
                "Customer.LegalId",
                "Customer.NationalCd",
                "Customer.Sex",
                "Customer.ShahabCd",
                "EtebarNew",
                "EtebarNew.ArzCode",
                "EtebarNew.ArzRate",
                "EtebarNew.BankCode",
                "EtebarNew.EconomicDtl",
                "EtebarNew.EconomicPrt",
                "EtebarNew.EtebarAm",
                "EtebarNew.EtebarDate",
                "EtebarNew.EtebarType",
                "EtebarNew.LastMatDate",
                "EtebarNew.MaliatNo",
                "EtebarNew.OwnerType",
                "EtebarNew.PersonCount",
                "EtebarNew.RequestNum",
                "EtebarNew.ShobeCode",
                "EtebarNew.TasResource"
            };
        }

        private async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, SendEtebarNewResult response)
        {
            if (response?.Errors?.Error == null || !response.Errors.Error.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response?.Errors?.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("Samat", error.ErrorCd.ToSafeString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                var errorItem = new ErrorItem
                {
                    Desc = error.ErrorDsc,
                    Code = message.RsCode,
                };

                if (propPath != null)
                {
                    if (message.RsCode == 4129 && !string.IsNullOrWhiteSpace(error.ErrorDsc))
                        message.FaMessage = error.ErrorDsc;

                    errorItem.ParamName = error.ErrorDsc;
                    errorItem.ParamPath = propPath;
                    errorItem.Desc = message.FaMessage;
                }

                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }

        #endregion
    }
}
