using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.In.Core.Installment.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }

        public string RespiteSerial { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        public string NowDateTime
        {
            get
            {
                return PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");
            }
        }

        public string FNAndRS
        {
            get
            {
                return FileNumber.Replace(".", "-") + "/" + RespiteSerial;
            }
        }

        public string RSCondition
        {
            get
            {
                return string.IsNullOrEmpty(RespiteSerial.Trim()) ? "is null" : "= '" + RespiteSerial + "'";
            }
        }

        public string PaymentId { get; set; }

        public string OrganizationCode { get; set; }

        public bool RequireOrganization { get; set; }

        public string BillNumber
        {
            get
            {
                if (!RequireOrganization && !string.IsNullOrEmpty(PaymentId))
                    return "*" + PaymentId;
                else if (!RequireOrganization && string.IsNullOrEmpty(PaymentId))
                    return "*1";
                else if (RequireOrganization && !string.IsNullOrEmpty(OrganizationCode))
                    return CreateOrganizationPaymentId(OrganizationCode, PaymentId);
                else return "*1";
            }
        }

        private string CreateOrganizationPaymentId(string organization, string paymentId)
        {
            string organizationCode = organization;
            string originalPayment = paymentId;
            int sumPayIdDigit = 0;
            char[] organizationCodeChars = organizationCode.ToCharArray();
            char[] paymentIdChars = originalPayment.ToCharArray();

            foreach (char chrPayId in organizationCodeChars)
                sumPayIdDigit += Convert.ToInt32(chrPayId) - 48;

            foreach (char chrPayId in paymentIdChars)
                sumPayIdDigit += Convert.ToInt32(chrPayId) - 48;
            return organizationCode + "/" + originalPayment + "/" + sumPayIdDigit.ToString();
        }
    }
}
