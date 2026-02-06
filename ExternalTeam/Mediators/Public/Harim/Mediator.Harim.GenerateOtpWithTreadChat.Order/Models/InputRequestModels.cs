using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Shared;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Helpers;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Order.Models
{
    public class InputRequest
    {
        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3863;NumericString=>1194;Length(16:19)=>3199")]
        public string CardNumber { get; set; }

        [Description("مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        [Description("کد پردازش تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string Action { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TerminalTypeCode { get; set; }

        [Description("نام دارنده کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardAcceptorName { get; set; }

        [Description("آدرس اینترنتی پذیرنده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardAcceptorUrl { get; set; }

        [Description("آدرس ایمیل پذیرنده­ی کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardAcceptorEmail { get; set; }

        [Description("شماره تلفن پذیرنده­ی کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardAcceptorTel { get; set; }

        [Description("نحوه ارسال رمز")]
        [JsonProperty(Required = Required.Always)]
        public int GetOtpType { get; set; }

        [Description("شماره همراه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string MobileNumber { get; set; }

        [Description("شماره کارت مقصد")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string PayeeCard { get; set; }

        [Description("شماره شناسایی پایانه پذیرنده فروشگاه")]
        public string AcceptorTerminalId { get; set; }

        [Description("شناسه موسسه درخواست کننده رمز پویا")]
        public string OtpRequesterId { get; set; }

        public string Acquire { get; set; }

        public void Validate()
        {
            var errors = new List<ErrorItemWithValue>();

            if (!string.IsNullOrWhiteSpace(AcceptorTerminalId) && AcceptorTerminalId.Length > 11)
                CommonHelper.GetErrorItems(errors, (int)RsCodeTypes.InvalidBase64Length, "AcceptorTerminalId", AcceptorTerminalId);

            if (!string.IsNullOrWhiteSpace(OtpRequesterId) && OtpRequesterId.Length > 8)
                CommonHelper.GetErrorItems(errors, (int)RsCodeTypes.InvalidBase64Length, "OtpRequesterId", OtpRequesterId);

            if (Action == ((int)ActionType.Remaining).ToString() && Amount.ToSafeString().ToSafeInt() != 0)
                CommonHelper.GetErrorItems(errors, (int)RsCodeTypes.InvalidInputAmount, "Amount", Amount);

            if (Action == ((int)ActionType.TransferTo).ToString() && string.IsNullOrEmpty(PayeeCard))
                CommonHelper.GetErrorItems(errors, (int)RsCodeTypes.WrongInputParameters, "PayeeCard", PayeeCard);

            if (errors.Any())
                throw new MediatorException(RsCodeTypes.WrongInputParameters.ToString(), (int)RsCodeTypes.WrongInputParameters, errors);
        }
    }
}
