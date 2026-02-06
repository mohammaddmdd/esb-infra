using Mediator.In.Cms.CheckInputIsPod.Models;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.CheckInputIsPod.Validator
{
    public class RequestValidator
    {
        internal static void CheckBankNameAndSendRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel, ILogger logger)
        {
            dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

            if (string.IsNullOrEmpty(bankName))
                logger.LogWarning($"ApiOptions don't have key: BankName");

            if (bankName?.ToLower() == "pasargad")
                CheckIsPod(dispatcherMessage, requestModel, logger);
        }
        private static void CheckIsPod(DispatcherMessage dispatcherMessage, RequestModel requestModel, ILogger logger)
        {
            PodValidation(requestModel);
            if (CheckInputIsPod(dispatcherMessage, requestModel))
            {
                var count = dispatcherMessage.MediadtorEndPoints.Count();
                if (dispatcherMessage.ApiOptions.ContainsKey("ESB-CMS-QueueConnectionName"))
                {
                    dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"] = dispatcherMessage.ApiOptions["ESB-CMSPod-QueueConnectionName"];
                    dispatcherMessage.MediadtorEndPoints[count - 1] = dispatcherMessage.ApiOptions["PodCmsActiveMqUrl"];
                }
                else
                    dispatcherMessage.MediadtorEndPoints[count - 1] = dispatcherMessage.ApiOptions["PodCmsUrl"];

                
                dispatcherMessage.SetExtraValue("IsPod", true);

                if (dispatcherMessage.ApiOptions.ContainsKey("Esb-In-MediatorsUsingCheckIsPod"))
                {
                    var mediatorNameSpaces = dispatcherMessage.ApiOptions["Esb-In-MediatorsUsingCheckIsPod"].Split(",");
                    foreach (var mediatorNameSpace in mediatorNameSpaces)
                    {
                        if (dispatcherMessage.MediatorNamespaces.Contains(mediatorNameSpace))
                        {
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(mediatorNameSpace);
                            logger.LogInformation($"NextStep: {mediatorNameSpace}.");
                        }
                    }
                }

            }

        }

        private static void PodValidation(RequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.CardNumber) && (requestModel.CardNumber.Length != 16 && requestModel.CardNumber.Length != 19))
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CardNumber" } });
        }

        private static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            return dispatcherMessage.ApiOptions["PodProductList"].Split(',').Any(item => item.Equals(requestModel.CardNumber.Substring(6, 2)));
        }
    }
}
