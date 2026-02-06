using Mediator.Ex.Chakad.CgwNotify.Order.Models;
using Mediator.Ex.Chakad.CgwNotify.Order.Models.SubModels;
using Mediator.Ex.Chakad.CgwNotify.Order.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;
using System.Text.Json;
//ESBEX-3888
//ESBEX-3416
namespace Mediator.Ex.Chakad.CgwNotify.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var json = dispatcherMessage.BodyBytes.ConvertToString();
                using var doc = JsonDocument.Parse(json); 
                var root = doc.RootElement;

                IInputRequest input;

                if (root.TryGetProperty("SerialNo", out _)) 
                    input = System.Text.Json.JsonSerializer.Deserialize<ChequeIssueInput>(json);
                
                else
                    input = System.Text.Json.JsonSerializer.Deserialize<InputRequest>(json);
                
                OutputRequest outputRequest = null;
                switch (input)
                {
                    case ChequeIssueInput chequeIssueInput:
                        {
                            outputRequest = OutputRequest.CreateFromCoreNotif(chequeIssueInput?.AccountOwners?.FirstOrDefault()?.AccountOwnerIdCode, chequeIssueInput?.SayadId);
                            break;
                        }
                    case InputRequest inputRequest:
                        {
                            outputRequest = OutputRequest.CreateFromCgwNotif(inputRequest);
                            break;
                        }
                }

                dispatcherMessage.SetExtraValue($"NotifKind", (int)NotifKind.CGW);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.MODERNBANKING.SIGNATURECHEQUENOTIFYFORASSURANCE", outputRequest.ToSafeJson());

                dispatcherMessage.IsPreMediationStep = true;

                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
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
    }
}
