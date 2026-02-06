using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
using Mediator.Ex.SamaCheque.AddCheque.Models;
using HeaderHelper = Mediator.Ex.SamaCheque.AddCheque.Helpers.HeaderHelper;

namespace Mediator.Ex.SamaCheque.AddCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                request.ValidateRequest();
                CalculateHeaderSamaRequest(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = OutputRequest.GenerateXMLRequest(request).ConvertToBytes();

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
                Message message;
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.AddChequeResponse?.AddChequeResult;

                if (response == null)
                    throw new MediatorException("AddChequeResponseIsNull", 1651);

                if (response.IsValid)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = Result.Set(response, await requestManager.GetResultMessageByRsCode(1)).ToJson();
                }
                else
                {
                    var errorList = response?.ErrorList?.Error;
                    message = await requestManager.GetResultMessageByRsCode(1651);

                    if (errorList == null || !errorList.Any())
                        dispatcherMessage.EndPointResponse = Result.Set(response, message, null).ToJson();
                    else if (errorList.Count == 1 && string.IsNullOrWhiteSpace(errorList[0].Field))
                    {
                        message = await requestManager.GetThirdPartyResultMessages("SamaCheque", errorList[0].ErrorCode);
                        dispatcherMessage.EndPointResponse = Result.Set(response, message).ToJson();
                    }
                    else
                    {
                        var inputProps = ExtractInputProperties();
                        var mappedErrorItems = (await Task.WhenAll(errorList.Select(e => ConvertToErrorItem(requestManager, inputProps, e)))).ToList();
                        dispatcherMessage.EndPointResponse = Result.Set(response, message, mappedErrorItems).ToJson();
                    }
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.ResponseHeaders = null;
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
            HeaderHelper.AddSoapHeader(dispatcherMessage);
            HeaderHelper.AddAuthHeader(dispatcherMessage);
        }
        private async Task<ErrorItem> ConvertToErrorItem(IRequestManager requestManager, List<string> props, Error error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessages("SamaCheque", error.ErrorCode);

            return new ErrorItem()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = error.Field.Split('.').LastOrDefault(),
                ParamPath = props.FirstOrDefault(p => p.IndexOf(error.Field, StringComparison.OrdinalIgnoreCase) >= 0) ?? error.Field
            };
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>()
                     {
                        "RequestInfo",
                        "NewCheque.Cheque",
                        "NewCheque.Beneficiery",
                        "NewCheque.Beneficiery.NationalId",
                        "NewCheque.Beneficiery.PersonType",
                        "NewCheque.Beneficiery.Gender",
                        "NewCheque.Beneficiery.ShahabId",
                        "NewCheque.Cheque.Amount",
                        "NewCheque.Cheque.BankCode",
                        "NewCheque.Cheque.BouncedAmount",
                        "NewCheque.Cheque.BouncedDate",
                        "NewCheque.Cheque.BouncedReason",
                        "NewCheque.Cheque.BranchBounced",
                        "NewCheque.Cheque.BranchOrigin",
                        "NewCheque.Cheque.ChannelKind",
                        "NewCheque.Cheque.CurrencyCode",
                        "NewCheque.Cheque.CurrencyRate",
                        "NewCheque.Cheque.DeadlineDate",
                        "NewCheque.Cheque.IBAN",
                        "NewCheque.Cheque.Serial",
                        "NewCheque.Cheque.LetterDate",
                        "NewCheque.Cheque.LetterNumber",
                        "NewCheque.Owner",
                        "NewCheque.Owner.Gender",
                        "NewCheque.Owner.NationalId",
                        "NewCheque.Owner.PersonType",
                        "NewCheque.Owner.ShahabId",
                     };
        }
        #endregion
    }
}
