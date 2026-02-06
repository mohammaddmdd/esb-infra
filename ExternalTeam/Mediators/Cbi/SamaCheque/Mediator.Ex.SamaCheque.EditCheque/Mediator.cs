using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.Ex.SamaCheque.EditCheque.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.SamaCheque.EditCheque.Helper.HeaderHelper;

namespace Mediator.Ex.SamaCheque.EditCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                request.ValidateRequest();
                CalculateHeaderSamaRequest(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = SamaRequest.GenerateXMLRequest(request).ConvertToBytes();

                dispatcherMessage.ContentType = "text/xml;charset=UTF-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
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
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>())?.Body?.EditChequeResponse?.EditChequeResult;

                if (response == null)
                    throw new MediatorException("SamaChequeResult null", 1651);

                if (response.IsValid)
                    dispatcherMessage.EndPointResponse = ResultModel.CreateSuccessResponse(await requestManager.GetResultMessageByRsCode(1), response).ToJson();
                else
                {
                    Message message;
                    List<ErrorItem> errorItems = null;

                    if (response?.ErrorList?.Errors?.Count == 1 && string.IsNullOrWhiteSpace(response.ErrorList.Errors[0].Field))
                        message = await requestManager.GetThirdPartyResultMessages("SamaCheque", response.ErrorList.Errors[0].ErrorCode);
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1651);
                        errorItems = await CalculateErrorListAsync(requestManager, response);
                    }

                    dispatcherMessage.EndPointResponse = ResultModel.CreateFailedResponse(message, errorItems, response).ToJson();
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods
        private void CalculateHeaderSamaRequest(DispatcherMessage dispatcherMessage)
        {
            HeaderHelper.CalculateHeaderReq(dispatcherMessage);
            HeaderHelper.CalculateAuthHeader(dispatcherMessage);
        }
        private async Task<List<ErrorItem>> CalculateErrorListAsync(IRequestManager requestManager, EditChequeResult response)
        {
            List<ErrorItem> errorList = null;
            if (response.ErrorList?.Errors != null && response.ErrorList.Errors.Any())
            {
                var pathList = new List<string>
                {
                    "EditCheque.IdCheque",
                    "EditCheque.BankCode",
                    "EditCheque.IBAN",
                    "EditCheque.Serial",
                    "EditCheque.BouncedDate",
                    "EditCheque.BouncedReason",
                    "EditCheque.BranchBounced",
                    "EditCheque.BranchOrigin",
                    "EditCheque.ChannelKind",
                    "EditCheque.CurrencyCode",
                    "EditCheque.CurrencyRate",
                    "EditCheque.DeadlineDate",
                    "EditCheque.LetterDate",
                    "EditCheque.LetterNumber",
                    "EditCheque.ClearInfo.ClearedBankCode",
                    "EditCheque.ClearInfo.ClearedBranch",
                    "EditCheque.ClearInfo.ClearedDate",
                    "EditCheque.ClearInfo.ClearedType",
                    "RequestInfo"
                };
                errorList = new List<ErrorItem>();
                foreach (var item in response.ErrorList.Errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages("SamaCheque", item.ErrorCode);
                    errorList.Add(new ErrorItem
                    {
                        Code = errorMessage.RsCode,
                        Desc = errorMessage.FaMessage,
                        ParamName = item.Field,
                        ParamPath = pathList.FirstOrDefault(f => f.IndexOf(item.Field, StringComparison.OrdinalIgnoreCase) >= 0) ?? item.Field
                    });
                }
            }
            return errorList;
        }
        #endregion
    }
}

