using Mediator.In.Satna.TransferSatna.Helper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.ComponentModel;

namespace Mediator.In.Satna.TransferSatna.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("TRANSACTION_CHANNEL_TYPE")]
        public string TransactionChannelType { get; set; }

        [JsonProperty("SOURCE_DEPOSIT_NUMBER")]
        public string SourceDepNum { get; set; }

        [JsonProperty("SENDER_CUSTOMER_NUMBER")]
        public string SenderCustomerNumber { get; set; }

        [JsonProperty("SENDER_SHAHAB_CODE")]
        public string SenderShahabCode { get; set; }

        [JsonProperty("SENDER_POSTAL_CODE")]
        public string SenderPostalCode { get; set; }

        [JsonProperty("SENDER_NATIONAL_CODE")]
        public string SenderNationalCode { get; set; }

        [JsonProperty("Sender_Name_Or_Company_Type")]
        public string SenderNameOrCompanyType { get; set; }

        [JsonProperty("SENDER_FAMILY_NAME_OR_COMPANY_NAME")]
        public string SenderFamilyNameOrCompanyName { get; set; }

        [JsonProperty("CURRENCY")]
        public string Currency { get; set; }

        [JsonProperty("AMOUNT")]
        public long Amount { get; set; }

        [JsonProperty("TRANSACTION_DATE")]
        public string TransactionDate { get; set; }

        [JsonProperty("DESTIONATION_DEPOSIT_NUMBER")]
        public string DestionationDepNum { get; set; }

        [JsonProperty("RECIEVER_NAME")]
        public string RecieverName { get; set; }

        [JsonProperty("RECIEVER_LAST_NAME")]
        public string RecieverlastName { get; set; }

        [JsonProperty("TRANSACTION_BILL_NUMBER")]
        public string TransactionBillNumber { get; set; }

        private string detailType;

        [JsonProperty("DETAIL_TYPE")]
        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnumNew>(detailType, out var _detailType) ? _detailType.ToString() : "GPAC";
            set => detailType = value;
        }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("IS_AUTO_VERIFY")]
        public bool? IsAutoVerify { get; set; }

        [JsonProperty("SENDER_RETURN_DEPOSIT_NUMBER")]
        public string SenderReturnDepositNumber { get; set; }

        [JsonProperty("COMMISSION_DEPOSIT_NUMBER")]
        public string CommissionDepositNumber { get; set; }

        [JsonProperty("DESTIONATION_BANK_CODE")]
        public string DestBankCode { get; set; }

        [JsonProperty("IS_FROM_BOX")]
        public bool? IsFromBox { get; set; }

        [JsonProperty("SENT_TO_CENTRAL_BANK_IBAN")]
        public string SentToCentralBankIban { get; set; }

        [JsonProperty("USER_ID")]
        public string UserId { get; set; }

        [JsonProperty("SOURCE_TM_BILL_NUMBER")]
        public string SourceTMBillNumber { get; set; }

        [JsonProperty("AUTO_CONFIRM_REQUEST")]
        public bool? AutoConfirmRequest { get; set; }

        [JsonProperty("GUILD_CODE")]
        public string GuildCode { get; set; }

        [JsonProperty("WALLET")]
        public string Wallet { get; set; }

        [JsonProperty("ITEM_USER_META_DATA")]
        public List<Detail> ItemUserMetaData { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<Detail> SystemMetaData { get; set; }

        [JsonProperty("ASYNC_TRACKER_ID")]
        public string AsyncTrackerId { get; set; }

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

        [JsonProperty("IP")]
        public string Ip { get; set; }

        [JsonProperty("DISCOUNT_PERCENT")]
        public int? DiscountPercent { get; set; }



        public static string CreateRequestModel(TransferSatnaRequest inputRequestModel, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }

            var samCode = dispatcherMessage.GetExtraValue<string>("SamCode");

            string asyncTrackerId = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].FirstOrDefault();

            var depositIban = dispatcherMessage.GetExtraValue<string>("DEPOSITIBAN");
            string sourceDepNum = inputRequestModel.SourceDepNum;
            if (depositIban != null)
                sourceDepNum = depositIban;

            ClientMappingConfigModel config = CommonHelper.GetCoreConfigModel(dispatcherMessage, accessToken, logger);

            return new OutputRequestModel
            {
                TransactionChannelType = inputRequestModel.TransactionChannelType != null ? ((int)inputRequestModel.TransactionChannelType).ToString("D2") : "02",
                SourceDepNum = sourceDepNum,
                SenderCustomerNumber = inputRequestModel.SenderCustomerNumber,
                SenderShahabCode = inputRequestModel.SenderShahabCode,
                SenderPostalCode = inputRequestModel.SenderPostalCode,
                SenderNationalCode = inputRequestModel.SenderNationalCode,
                SenderNameOrCompanyType = inputRequestModel.SenderNameOrCompanyType,
                SenderFamilyNameOrCompanyName = inputRequestModel.SenderFamilyNameOrCompanyName,
                Currency = "IRR",
                Amount = inputRequestModel.Amount,
                TransactionDate = inputRequestModel.TransactionDate,
                DestionationDepNum = inputRequestModel.DestionationDepNum,
                RecieverName = inputRequestModel.RecieverName,
                RecieverlastName = inputRequestModel.RecieverLastname,
                TransactionBillNumber = inputRequestModel.TransactionBillNumber,
                DetailType = inputRequestModel.DetailType,
                Description = inputRequestModel.Description,
                TransactionId = inputRequestModel.TransactionId,
                IsAutoVerify = inputRequestModel.IsAutoVerify,
                SenderReturnDepositNumber = inputRequestModel.SenderReturnDepositNumber,
                CommissionDepositNumber = inputRequestModel.CommissionDepositNumber,
                DestBankCode = inputRequestModel.DestBankCode,
                IsFromBox = inputRequestModel.IsFromBox,
                SentToCentralBankIban = inputRequestModel.SentToCentralBankIban,
                SourceTMBillNumber = inputRequestModel.SourceTMBillNumber,
                AutoConfirmRequest = inputRequestModel.AutoConfirmRequest,
                GuildCode = inputRequestModel.GuildCode,
                Wallet = inputRequestModel.Wallet,
                ItemUserMetaData = inputRequestModel.ItemUserMetaData,
                SystemMetaData = inputRequestModel.SystemMetaData?.Select(x => new Detail
                {
                    Key = x.Key,
                    Value = x.Value
                }).ToList(),
                AsyncTrackerId = asyncTrackerId,
                AccessToken = accessToken,
                Reversible = inputRequestModel.Reversible,
                UserName = config.Username,
                Password = config.Password,
                BranchCode = samCode,
                Ip = config.Ip,
                DiscountPercent = inputRequestModel.DiscountPercent.ToSafeInt(),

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