using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.ParsianTopupSale.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.ParsianTopupSale
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();
                request.Validate(dispatcherMessage.Client.OrganizationCodes);

                var auth = $"{SystemSettings.RequestManagerOptions.MediatorOptions["ParsianTopupUsername"]}:{SystemSettings.RequestManagerOptions.MediatorOptions["ParsianTopupPassword"]}";
                var authHeader = $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes(auth))}";
                HeadersHelper.AddHeader(dispatcherMessage, "Authorization", authHeader);

                var newBody = new
                {
                    request.ReferenceId,
                    request.Amount,
                    request.MobileNumber,
                    request.MobileNoSender,
                    ProductId = (int)Enum.Parse(typeof(OperatorAndProductNameEnum), request.OperatorName + "_" + request.ProductName),
                    Pan = request.CardNumber,
                    TerminalNo = SystemSettings.RequestManagerOptions.MediatorOptions["ParsianTopupTerminalNo"],
                    Poscondition = (int)request.TerminalType,
                    OperatorId = (int)request.OperatorName
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(newBody);
                dispatcherMessage.ContentType = "application/json";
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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                Message message;
                if (response.StatusCode == 0 && response.TransactionId != 0)
                    message = await requestManager.GetResultMessageByRsCode(1);
                else
                    message = await requestManager.GetThirdPartyResultMessages("ParsianTopup", response.StatusCode.ToString());

                string result;
                if (message.RsCode == 1)
                {
                    result = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        TransactionId = response.TransactionId.ToSafeString(),
                        TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss")
                    }.ToJson();
                }
                else
                {
                    result = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
