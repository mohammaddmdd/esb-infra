using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.RevokElectronicCheque.Models
{

    public class ResultDataModel
    {
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public string CallbackUrl { get; set; }
        internal static ResultDataModel Create(DispatcherMessage dispatcherMessage, ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }
            var sayadId = dispatcherMessage.GetExtraValue<string>($"SayadId");
            
            return new ResultDataModel
            {
                RequestId = response.OtherValues?.GetValue("requestId"),
                Owner = response.OtherValues?.GetValue("owner"),
                Holder = response.OtherValues?.GetValue("holder"),
                CertificateProfileTypeId = response.OtherValues?.GetValue("certificateProfileTypeId"),
                CertificateAlias = response.OtherValues?.GetValue("certificateAlias"),
                DataToBeSigned = response.OtherValues?.GetValue("dataToBeSigned").Replace("\r", "&#x0D;"),
                DataToBeDisplayed = $"{sayadId} در خواست امضای دیجیتال برای ابطال چک با شماره صیاد",
                CallbackUrl = dispatcherMessage.ApiOptions["ESB-In-ESBVipServerAddress"],
            };
        }
    }
}


