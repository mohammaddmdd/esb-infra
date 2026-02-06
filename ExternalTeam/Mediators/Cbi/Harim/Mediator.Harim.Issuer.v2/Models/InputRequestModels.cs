using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Harim.Issuer.v2.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسال")]
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [Description("شناسه ارتباطی")]
        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [Description("اطلاعات کارت به صورت رمزنگاری شده")]
        [JsonProperty("encOtpRequestData")]
        public EncOtpRequestData EncOtpRequestData { get; set; }

        [Description("مبلغ تراکنش")]
        [JsonProperty("amount")]
        public string Amount { get; set; }

        [Description("شماره پذیرنده کارت")]
        [JsonProperty("acquire")]
        public string Acquire { get; set; }

        [Description("کد نوع پایانه")]
        [JsonProperty("terminalTypeCode")]
        public string TerminalTypeCode { get; set; }

        [Description("کد پردازش تراکنش")]
        [JsonProperty("prCode")]
        public string PrCode { get; set; }

        [Description("کد نوع کسب و کار پذیرنده کارت")]
        [JsonProperty("mcc")]
        public string Mcc { get; set; }

        [JsonProperty("cardAcceptorId")]
        public string CardAcceptorId { get; set; }

        [JsonProperty("cardAcceptorName")]
        public string CardAcceptorName { get; set; }

        [JsonProperty("cardAcceptorUrl")]
        public string CardAcceptorUrl { get; set; }

        [JsonProperty("cardAcceptorEmail")]
        public string CardAcceptorEmail { get; set; }

        [JsonProperty("cardAcceptorTel")]
        public string CardAcceptorTel { get; set; }

        [JsonProperty("acceptorTerminalId")]
        public string AcceptorTerminalId { get; set; }

        [JsonProperty("otpRequesterId")]
        public string OtpRequesterId { get; set; }

        public void Validate()
        {
            if (Trace.Length > 8)
                throw new MediatorException("Invalid \"trace\" length", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "invalid length", ParamName = "trace" } }, new object[] { "Code", "INVALID_LENGTH" });

            else if (OtpRequesterId.ToSafeString().Length > 8)
                throw new MediatorException("Invalid \"otpRequesterId\" length", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "invalid length", ParamName = "otpRequesterId" } }, new object[] { "Code", "INVALID_LENGTH" });

            else if (AcceptorTerminalId.ToSafeString().Length > 11)
                throw new MediatorException("Invalid \"acceptorTerminalId\" length", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "invalid length", ParamName = "acceptorTerminalId" } }, new object[] { "Code", "INVALID_LENGTH" });

            else if (PrCode == "31" && Amount.ToSafeString().ToSafeInt() != 0)
                throw new MediatorException("Invalid \"amount\" value", 400, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Desc = "invalid value", ParamName = "amount" } }, new object[] { "Code", "INVALID_VALUE" });
        }
    }
}
