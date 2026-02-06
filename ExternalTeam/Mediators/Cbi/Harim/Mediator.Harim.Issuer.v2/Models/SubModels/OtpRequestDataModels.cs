using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Harim.Issuer.v2.Models.SubModels
{
    public class InputOtpRequestData
    {
        [JsonProperty("cardInfo")]
        public InputCardInfo CardInfo { get; set; }
        [JsonProperty("activationCode")]
        public string ActivationCode { get; set; }
        [JsonProperty("payeeCard")]
        public string PayeeCard { get; set; }

        public void Validate()
        {
            if (CardInfo?.Pan?.Length != 16)
                throw new MediatorException("Invalid pan's length", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "invalid length", ParamName = "pan" } }, new object[] { "Code", "INVALID_LENGTH" });
        }
    }

    public class OutputOtpRequestData
    {
        [JsonProperty("cardInfo")]
        public OutputCardInfo CardInfo { get; set; }
        [JsonProperty("activationCode")]
        public string ActivationCode { get; set; }
        [JsonProperty("payeeCard")]
        public string PayeeCard { get; set; }

        public static OutputOtpRequestData Set(InputOtpRequestData otpRequestData)
        {
            if (otpRequestData?.CardInfo == null)
                return null;

            return new OutputOtpRequestData()
            {
                CardInfo = OutputCardInfo.Set(otpRequestData.CardInfo),
                ActivationCode = string.Empty,
                PayeeCard = string.IsNullOrWhiteSpace(otpRequestData.PayeeCard) ? null : otpRequestData.PayeeCard
            };
        }
    }
}
