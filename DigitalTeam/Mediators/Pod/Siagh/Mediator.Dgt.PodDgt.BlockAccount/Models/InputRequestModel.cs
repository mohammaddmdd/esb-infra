using Mediator.Dgt.PodDgt.BlockAccount.Helpers;
using Mediator.Dgt.PodDgt.BlockAccount.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.BlockAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شماره شبا
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        ///کد سازمان مسدود کننده	
        /// </summary>
        public int? Organization { get; set; }

        /// <summary>
        ///شناسه کاربر
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        ///نوع کیف پول
        /// </summary>
        public string Wallet { get; set; }

        /// <summary>
        ///کد ارز
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        ///نوع مسدودی
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        ///شناسه یکتا مسدودی
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        ///مبلغ مسدودی
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        ///عنوان نامه
        /// </summary>
        public string LetterTitle { get; set; }

        /// <summary>
        ///شماره نامه مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Number { get; set; }

        /// <summary>
        ///تاریخ نامه
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string LetterDate { get; set; }

        /// <summary>
        ///شرح نامه	
        /// </summary>
        public string LetterDescription { get; set; }

        /// <summary>
        ///علت نامه مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BlockLetterCause { get; set; }

        /// <summary>
        ///ادرس فایل تصویر نامه
        /// </summary>
        public string LetterFileAddress { get; set; }

        /// <summary>
        ///پیامک اطلاع رسانی به مشتری
        /// </summary>
        public string SendSms { get; set; }

        /// <summary>
        ///تاریخ پایان مسدودی به صورت خودکار
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string DueDate { get; set; }

        /// <summary>
        ///درگاه سرویس گیرنده
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(Pure,Siagh,Pod)=>1194")]
        public string Port { get; set; }

        /// <summary>
        /// کد پیگیری منحصر به فرد در سامانه بانک / موسسه اجرا کننده حکم
        /// </summary>
        public long? TrackingCode { get; set; }

        internal void SetCurrencyDefaultValue(string defaultCurrency)
        {
            if (string.IsNullOrWhiteSpace(Currency))
                Currency = defaultCurrency;
        }

        internal void SetTypeDefaultValue(string defaultType)
        {
            if (string.IsNullOrWhiteSpace(Type))
                Type = defaultType;
        }

        internal void SetLetterDescriptionDefaultValue()
        {
            if (string.IsNullOrWhiteSpace(LetterDescription))
                LetterDescription = $"مقدار شبا{Iban.ToSafeString()}با شماره نامه{Number.ToSafeString()}به دستور سازمان{(Organization == null ? string.Empty : Organization.ToSafeString())}مسدود گردید";
        }

        internal void SetLetterDateDefaultValue()
        {
            if (string.IsNullOrWhiteSpace(LetterDate))
                LetterDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString();
        }

        internal void SetLetterTitleDefaultValue()
        {
            if (string.IsNullOrWhiteSpace(LetterTitle))
                LetterTitle = $"مسدودی شماره شبا {Iban.ToSafeString()} در سیاق";
        }

        internal void SetWalletDefaultValue(string wallet)
        {
            Wallet = wallet;
        }

        internal void SetPriorityOfIbanAndUserId()
        {
            if (!string.IsNullOrWhiteSpace(Iban) && !string.IsNullOrWhiteSpace(UserId))
                UserId = string.Empty;
        }

        public void SetOutputIban(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(Iban))
                Iban = Iban.RemoveIBansIR(logger);
        }

        internal void ValidateAmount(string expectedType)
        {
            if (Type == expectedType && Amount == null)
                throw new MediatorException("Invalidinput", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItem>
                { new ErrorItem { Code = (int)RsCodeTypes.RequiredParameterIsNotEntered, Desc = "", ParamName = ConstVariables.RequestEsbPropAmount , ParamPath = ConstVariables.RequestEsbPropAmount } });
        }

        internal void SetPortDefaultValue(string defaultPort)
        {
            if (string.IsNullOrWhiteSpace(Port))
                Port = defaultPort;
        }
    }
}
