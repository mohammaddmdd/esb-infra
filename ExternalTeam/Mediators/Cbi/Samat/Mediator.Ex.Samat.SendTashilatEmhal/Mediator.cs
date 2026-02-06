using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Samat.SendTashilatEmhal.Helpers;
using Mediator.Ex.Samat.SendTashilatEmhal.Models;
using Mediator.Ex.Samat.SendTashilatEmhal.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2992
namespace Mediator.Ex.Samat.SendTashilatEmhal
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

                var samatUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SamatUsername);
                var samatPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SamatPassword);
                CalculateHeaders(dispatcherMessage, samatUsername, samatPassword);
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
                    throw new MediatorException("SendTashilatEmhalResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = ((await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.SendTashilatEmhalResponse?.SendTashilatEmhalResult) ?? throw new MediatorException("SendTashilatEmhalResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var rsCode = !response.HasError.ToSafeBool() && response.ReturnValue.ToSafeBool() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                Result result;
                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = Result.Set(message);
                else
                {
                    var errorList = await GenerateErrorList(message, requestManager, response);
                    result = Result.Set(message, errorList);
                }
                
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

        #region Private Methods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string samatUsername, string samatPassword)
        {
            var auth = $"{samatUsername}:{samatPassword}";
            string authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.SoapAction,"http://tempuri.org/ISamatService/SendTashilatEmhal"},
                { MediatorConst.Authorization, authBasic},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }
        
        private static List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.ContractType)}",
                $"{nameof(InputRequest.EmhalBnft)}",
                $"{nameof(InputRequest.EmhalType)}",
                $"{nameof(InputRequest.EmhalAmount)}",
                $"{nameof(InputRequest.EmhalBase)}",
                $"{nameof(InputRequest.EmhalDate)}",
                $"{nameof(InputRequest.RequestNum)}",
                $"{nameof(InputRequest.EndDate)}",
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, SendTashilatEmhalResult response)
        {
            if (response?.Errors.Error == null || !response.Errors.Error.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response?.Errors.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, error.ErrorCd.ToSafeString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                var errorItem = new ErrorItem
                {
                    Desc = message.FaMessage,
                    Code = message.RsCode,
                };

                if (propPath != null)
                {
                    errorItem.ParamName = error.ErrorDsc;
                    errorItem.ParamPath = propPath;
                }
                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }

        #endregion
    }
}