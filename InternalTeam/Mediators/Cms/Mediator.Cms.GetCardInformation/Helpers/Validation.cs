using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Mediator.Cms.GetCardInformation.Helpers
{
    public static class Validation
    {
        public static string ValidateCardNumber(DispatcherMessage dispatcherMessage)
        {
            string cardNumber = string.Empty;
            if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.BranchGateWebService.CardManagerWebService.getShetabCardInfo"))
            {
                if (!Convert.ToBoolean(dispatcherMessage.ApiOptions["CheckOwnerMobileNumberInCardInformation"]))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    throw new CheckOwnerMobileNumberException();    
                }
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                cardNumber = xmlElement.GetXmlPropValue("sourceCardNumber");
            }
            else
            {
                var requestStr = dispatcherMessage.GetExtraValue<string>("CardHolderAuthReq");
                if (string.IsNullOrEmpty(requestStr))
                    requestStr = dispatcherMessage.BodyBytes.ConvertToString();

                var property = JObject.Parse(requestStr).Properties().SingleOrDefault(x => x.Name == "CardNumber" || x.Name == "SourceCardNumber");
                if (property != null)
                    cardNumber = property.Value.ToString();

            }
            if (string.IsNullOrEmpty(cardNumber))
                throw new MediatorException("CardNumber is invalid", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CardNumber" } });

            return cardNumber;
        }
    }

    public class CheckOwnerMobileNumberException :Exception
    {

    }
}
