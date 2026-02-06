using Mediator.Core.TransferSatnaRequestB2C.Helper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.ComponentModel;


namespace Mediator.Core.TransferSatnaRequestB2C
{
    internal class OutputRequestModel
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }
       
        [JsonProperty("AMOUNT")]
        public string Amount { get; set; }

        [JsonProperty("DESCRIPTION")]
        public string Description { get; set; }

        [JsonProperty("SOURCE_DEPOSIT_NUMBER")]
        public string SourceAccount { get; set; }

        [JsonProperty("RECIEVER_NAME")]
        public string RecieverNameOrCompanyType { get; set; }

        [JsonProperty("RECIEVER_LAST_NAME")]
        public string RecieverFamilyNameOrCompanyName { get; set; }

        [JsonProperty("DESTINATION_IBAN")]
        public string DestinationIban { get; set; }

        [JsonProperty("DESTINATION_BANK_CODE")]
        public string DestBankCode { get; set; }
        
        [JsonProperty("INSTRUCTION_ID")]
        public string InstructionId { get; set; }

        [JsonProperty("RECIEVER_PHONE_NUMBER")]
        public string RecieverPhoneNumber { get; set; }

        [JsonProperty("RECIEVER_NATIONAL_CODE")]
        public string RecieverNationalCode { get; set; }

        [JsonProperty("RECIEVER_POSTAL_CODE")]
        public string RecieverPostalCode { get; set; }

        [JsonProperty("ASYNC_TRACKER_ID")]
        public string AsyncTrackerId { get; set; }

        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        [JsonProperty("REVERSIBLE")]
        public bool Reversible { get; set; }

        [JsonProperty("USERNAME")]
        public string UserName { get; set; }

        [JsonProperty("BRANCH_CODE")]
        public string BranchCode { get; set; }

        [JsonProperty("IS_AUTO_VERIFY")]
        public bool IsAutoVerify { get; set; }

        [JsonProperty("TRANSACTION_CHANNEL_TYPE")]
        public string TransactionChannelType { get; set; }

        [JsonProperty("ITEM_USER_META_DATA")]
        public List<Detail> ItemUserMetaData { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<Detail> SystemMetaData { get; set; }

        private string detailType;

        [JsonProperty("DETAIL_TYPE")]
        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnumNew>(detailType, out var _detailType) ? _detailType.ToString() : "GPAC";
            set => detailType = value;
        }

        public static string CreateRequestModel(RequestModel inputRequestModel, DispatcherMessage dispatcherMessage, ILogger logger)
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
                Amount =inputRequestModel.Amount,
                DetailType =inputRequestModel.DetailType,
                Description =inputRequestModel.Description,
                SourceAccount =inputRequestModel.SourceAccount,
                RecieverNameOrCompanyType =inputRequestModel.RecieverNameOrCompanyType,
                RecieverFamilyNameOrCompanyName =inputRequestModel.RecieverFamilyNameOrCompanyName,
                DestinationIban =inputRequestModel.DestinationIban,
                DestBankCode =inputRequestModel.DestBankCode,
                InstructionId =inputRequestModel.InstructionId,
                RecieverPhoneNumber =inputRequestModel.RecieverPhoneNumber,
                RecieverNationalCode =inputRequestModel.RecieverNationalCode,
                RecieverPostalCode =inputRequestModel.RecieverPostalCode,
                UserName = config.Username,
                AccessToken = accessToken,
                AsyncTrackerId = asyncTrackerId,
                IsAutoVerify = isAutoVerify,
                Reversible = inputRequestModel.Reversible,
                BranchCode = config.Branch,
                TransactionChannelType = inputRequestModel.TransactionChannelType != null ? ((int)inputRequestModel.TransactionChannelType).ToString("D2") : "02",
                ItemUserMetaData = inputRequestModel.ItemUserMetaData,
                SystemMetaData = inputRequestModel.SystemMetaData?.Select(x => new Detail
                {
                    Key = x.Key,
                    Value = x.Value
                }).ToList(),
            }.ToSafeJson();
        }

        public enum DetailTypeEnumNew
        {
            [Description("واریز حقوق")]
            POSA = 1,
            [Description("امور بیمه خدمات")]
            IOSP = 2,
            [Description("امور درمانی")]
            HIPA = 3,
            [Description("امور سرمایه گذاری و بورس")]
            ISAP = 4,
            [Description("امور ارزی")]
            FXAP = 5,
            [Description("تادیه دیون")]
            DRPA = 6,
            [Description("امور بازنشستگی")]
            RTAP = 7,
            [Description("معاملات")]
            MPTP = 8,
            [Description("معاملات اموال غیرمنقول")]
            IMPT = 9,
            [Description("مدیریت نقدینگی")]
            LMAP = 10,
            [Description("عوارض گمرکی")]
            CDAP = 11,
            [Description("تسویه مالیاتی")]
            TCAP = 12,
            [Description("سایر خدمات دولتی")]
            GEAC = 13,
            [Description("بازپرداخت تسهیلات")]
            LRPA = 14,
            [Description("تودیع وثیقه")]
            CCPA = 15,
            [Description("هزینه عمومی و امور روزمره")]
            GPAC = 16,
            [Description("کمکهای نقدی و خیریه")]
            CPAC = 17,
            [Description("خرید کالا")]
            GPPC = 18,
            [Description("خرید خدمات")]
            SPAC = 19
        }
    }
}
