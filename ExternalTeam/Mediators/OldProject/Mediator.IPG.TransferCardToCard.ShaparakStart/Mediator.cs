using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.IPG.TransferCardToCard.ShaparakStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            string result;
            Request requestItem = new Request();

            requestItem = requestContents.JsonDeserialize<Request>();

            if (IsBadRequest(requestItem))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson(); ;
                return;
            }

            var validationList = ValidateRequest(requestItem);
            if (validationList.Any(x => !x.isValid))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                var errors = validationList.Where(x => x.isValid == false).Select(x => new Errors
                {
                    ErrorCode = 2,
                    ErrorDescription = message.EnMessage,
                    ExtraData = "",
                    OriginalValue = x.paramValue,
                    ReferenceName = x.paramName
                }).ToList();

                result = new
                {
                    StatusCode = 200,
                    Response = new Response
                    {
                        Status = 2,
                        Errors = errors
                    }
                }.ToJson();

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            else
            {
                dispatcherMessage.SetExtraValue("ShaparakAmount", requestItem.Amount.ToString());
                dispatcherMessage.SetExtraValue("ShaparakTrackingNumber", requestItem.TrackingNumber);
                var year = requestItem.ExpiryDate.Substring(0, 2);
                var month = requestItem.ExpiryDate.Substring(2, 2);
                var transactionId = await requestManager.GenerateTransactionIdByRandNumber(dispatcherMessage.Client, requestItem.TrackingNumber);

                var approvalCode = Convert.ToInt64(requestItem.ApprovalCode);

                var IpgRequestModel = new IPGRequest()
                {
                    TransactionId = transactionId,
                    SourceCardNumber = requestItem.SourcePAN,
                    DestinationCardNumber = requestItem.DestinationPAN,
                    Amount = requestItem.Amount,
                    Pin2 = requestItem.Pin,
                    Cvv2 = requestItem.Cvv2,
                    ExpireMonth = Convert.ToInt32(month),
                    ExpireYear = Convert.ToInt32(year),
                    AuthorizeRefNumber = approvalCode,
                    ClientIP = requestItem.SourceAddress,
                    TerminalCode = Convert.ToInt32(requestItem.TerminalNumber),
                    MerchantCode = Convert.ToInt32(requestItem.AcceptorCode),
                    Terminal = requestItem.TerminalType,
                    DesCardName = "نازنین",
                    ClientMobileNumber = "09123456789"
                }.ToJson();

                dispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(IpgRequestModel);
                dispatcherMessage.IsPreMediationStep = true;
            }
            dispatcherMessage.ContentType = "application/json";
        }

        private bool IsBadRequest(Request model)
        {
            return
                  !Enum.IsDefined(typeof(SecurityControlType), model.SecurityControl) ||
                  !Enum.IsDefined(typeof(LanguageEnum), model.Localization) ||
                  !Enum.IsDefined(typeof(TerminalType), model.TerminalType);
        }

        private List<(bool isValid, string paramName, string paramValue)> ValidateRequest(Request request)
        {
            List<(bool isValid, string paramName, string paramValue)> validationList = new List<(bool isValid, string paramName, string paramValue)>();

            if (request.TrackingNumber.Length < 8 || request.TrackingNumber.Length > 64)
                validationList.Add((false, "TrackingNumber", request.TrackingNumber));
            if (request.SourcePAN.Length < 16 || request.SourcePAN.Length > 19)
                validationList.Add((false, "SourcePAN", request.SourcePAN));
            if (request.DestinationPAN.Length < 16 || request.DestinationPAN.Length > 19)
                validationList.Add((false, "DestinationPAN", request.DestinationPAN));
            if (request.Amount.ToString().Length < 1 || request.Amount.ToString().Length > 12)
                validationList.Add((false, "Amount", request.Amount.ToString()));
            if (request.Pin.ToString().Length < 5 || request.Pin.ToString().Length > 512)
                validationList.Add((false, "Pin", request.Pin.ToString()));
            if (request.Cvv2.ToString().Length < 3 || request.Cvv2.ToString().Length > 512)
                validationList.Add((false, "Cvv2", request.Cvv2.ToString()));
            if (request.ExpiryDate.ToString().Length != 4)
                validationList.Add((false, "ExpiryDate", request.ExpiryDate.ToString()));
            if (((int)request.SecurityControl).ToString().Length < 1 || ((int)request.SecurityControl).ToString().Length > 2)
                validationList.Add((false, "SecurityControl", request.SecurityControl.ToString()));
            if (request.ApprovalCode.ToString().Length < 8 || request.ApprovalCode.ToString().Length > 64)
                validationList.Add((false, "ApprovalCode", request.ApprovalCode.ToString()));
            if (!string.IsNullOrEmpty(request.ReferenceNumber) && (request.ReferenceNumber.Length < 1 || request.ReferenceNumber.Length > 30))
                validationList.Add((false, "ReferenceNumber", request.ReferenceNumber));
            if (request.SourceAddress.Length < 5 || request.SourceAddress.Length > 64)
                validationList.Add((false, "SourceAddress", request.SourceAddress));
            if (((int)request.Localization).ToString().Length != 1)
                validationList.Add((false, "Localization", request.Localization.ToString()));
            if (request.AcceptorCode.Length < 8 || request.AcceptorCode.Length > 15)
                validationList.Add((false, "AcceptorCode", request.AcceptorCode));
            if (request.TerminalNumber.Length != 8)
                validationList.Add((false, "TerminalNumber", request.TerminalNumber));
            if (((int)request.TerminalType).ToString().Length != 1)
                validationList.Add((false, "TerminalType", request.TerminalType.ToString()));

            return validationList;
        }
    }
}

