using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using Mediator.TransferSatnaB2B.Helper;

namespace Mediator.TransferSatnaB2B.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("SOURCE_DEPOSIT_NUMBER")]
        public string MoneySourceAccount { get; set; }

        [JsonProperty("AMOUNT")]
        public string Amount { get; set; }

        [JsonProperty("DESTIONATION_BANK_CODE")]
        public string DestBankCode { get; set; }

        [JsonProperty("DETAIL_TYPE")]
        public string MessageCode { get; set; }

        [JsonProperty("DESCRIPTION")]
        public string Detail { get; set; }

        [JsonProperty("CODE_DETAIL")]
        public string CodeDetail { get; set; }

        [JsonProperty("CURRENCY")]
        public string Currency { get; set; }

        [JsonProperty("TRANSACTION_CHANNEL_TYPE")]
        public string TransactionChannelType { get; set; }

        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        [JsonProperty("REVERSIBLE")]
        public bool Reversible { get; set; }

        [JsonProperty("USERNAME")]
        public string UserName { get; set; }

        [JsonProperty("PASSWORD")]
        public string Password { get; set; }

        [JsonProperty("BRANCH_CODE")]
        public string BranchCode { get; set; }

        [JsonProperty("ASYNC_TRACKER_ID")]
        public string AsyncTrackerId { get; set; }

        [JsonProperty("IS_AUTO_VERIFY")]
        public bool IsAutoVerify { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<Detail> SystemMetaData { get; set; }

        public static string CreateRequestModel(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }

            string asyncTrackerId = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].FirstOrDefault();

            bool isAutoVerify = false;
            var enableVerifyHasValue = dispatcherMessage.ApiOptions.TryGetValue("EnableVerify", out var enableVerify);
            if (enableVerifyHasValue)
                isAutoVerify = enableVerify.ToSafeBool();

            ClientMappingConfigModel config = CommonHelper.GetCoreConfigModel(dispatcherMessage, accessToken, logger);

            return new OutputRequestModel
            {
               TransactionId = inputRequestModel.TransactionId,
               MoneySourceAccount = inputRequestModel.MoneySourceAccount,
               Amount = inputRequestModel.Amount,
               DestBankCode = inputRequestModel.DestBankCode,
               MessageCode = inputRequestModel.MessageCode,
               Detail = inputRequestModel.Detail,
               CodeDetail = inputRequestModel.CodeDetail,
                Currency = "IRR",
                TransactionChannelType = inputRequestModel.TransactionChannelType != null ? ((int)inputRequestModel.TransactionChannelType).ToString("D2") : "02",
                AccessToken = accessToken,
                Reversible = inputRequestModel.Reversible,
                UserName = config.Username,
                Password = config.Password,
                BranchCode = config.Branch,
                IsAutoVerify = isAutoVerify,
                AsyncTrackerId = asyncTrackerId,
                SystemMetaData = inputRequestModel.SystemMetaData?.Select(x => new Detail
                {
                    Key = x.Key,
                    Value = x.Value
                }).ToList(),
            }.ToSafeJson();
        }
    }
}

