using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Models
{

    public class ResultDataTestModel
    {
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public string CallbackUrl { get; set; }
        internal static ResultDataTestModel Create(DispatcherMessage dispatcherMessage, otherValues response)
        {
            if (response == null)
            {
                return null;
            }
            var sayadId = dispatcherMessage.GetExtraValue<string>($"SayadId");
            return new ResultDataTestModel()
            {
                RequestId = response?.GetValue("requestId"),
                Owner = response?.GetValue("owner"),
                Holder = response?.GetValue("holder"),
                CertificateProfileTypeId = response?.GetValue("certificateProfileTypeId"),
                CertificateAlias = response?.GetValue("certificateAlias"),
                DataToBeSigned = response?.GetValue("dataToBeSigned"),
                DataToBeDisplayed = $"{sayadId} در خواست امضای دیجیتال برای ابطال چک با شماره صیاد",
                CallbackUrl = dispatcherMessage.ApiOptions["ESB-In-ESBVipServerAddress"],
            };
        }
    }
}


