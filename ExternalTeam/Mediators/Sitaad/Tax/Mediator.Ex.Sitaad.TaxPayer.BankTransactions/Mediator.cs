using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Shares;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Helpers;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels;

// ESBEX-2924
namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bodyStr = dispatcherMessage.GetExtraValue<string>(MediatorConst.ExtraInput);
                if (string.IsNullOrEmpty(bodyStr))
                    bodyStr = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = bodyStr.JsonDeserialize<List<InputRequest>>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                var extraDataList = new List<ExtraData>();                
                foreach (var item in inputRequest)
                {
                    var extraData = ExtraData.Set(item.TransactionCode, item.DocumentNumber, item.Id.DecimalStringToLong());
                    extraDataList.Add(extraData);
                }

                dispatcherMessage.SetExtraValue(MediatorConst.ExtraData, extraDataList.ToSafeJson());

                var token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Token);
                var packageId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageId);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var auth = dispatcherMessage.GetExtraValue<string>(MediatorConst.SitaadTaxToken);
                CalculateHeaders(dispatcherMessage, token, packageId, apiKey, auth);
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
                    throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (response?.Result?.Data?.Details is null || !response.Result.Data.Details.Any())
                    throw new MediatorException("SitaadDetailsResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var extraDataList = dispatcherMessage.GetExtraValue<string>(MediatorConst.ExtraData).JsonDeserialize<List<ExtraData>>();                

                foreach (var item in response.Result.Data.Details)
                {
                    var extraData = extraDataList.FirstOrDefault(x => x.IdentityNumber == item.Id);
                    if (extraData != null)
                    {
                        item.TransactionCode = extraData.TransactionCode;
                        item.DocumentNumber = extraData.DocumentNumber;
                    }
                    else
                        logger.LogWarning($"Not match {item.Id}");
                }
                var result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                var resultJson = result.ToSafeJson();
                dispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.SITAAD.TAXPAYER.BANKTRANSACTIONS", resultJson);
                dispatcherMessage.EndPointResponse = resultJson;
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token, string packageId, string apikey, string auth)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.ApiKey,apikey},
                { MediatorConst.TokenHeader,token},
                { MediatorConst.ClientAddressHeader,dispatcherMessage.ClientIp},
                { MediatorConst.ContentType,MediatorConst.JsonContentType},
                { MediatorConst.PackageIdHeader,packageId},
                { MediatorConst.Authorization,auth}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}