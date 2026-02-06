using Mediator.In.Ach.TransferPaya.Enums;
using Mediator.In.Ach.TransferPaya.Helper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.In.Ach.TransferPaya.Models
{

    public class OutputRequestModel
    {
        //senderReturnDepositNumber
        //dueDate
        //autoConfirmRequest
        //comment
        //srcComment
        //destComment
        //phoneNumber
        //mobileNumber
        //detailType ==> RemitaneInfo part-1 , comment  part-2 
        //sentToCentralBankIban
        //transactionBillNumber
        //asyncTrackerId
        //isFromBox
        //transactionChannelType if ==> Teller 
        // GroupCT
        //BranchCode
        //sourceTMBillNumber => Instruction Identification

        [JsonProperty("RETURN_DEPOSIT_NUMBER")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty("DUE_DATE")]
        public DateTime? DueDate { get; set; }

        [JsonProperty("IS_AUTO_VERIFY")]
        public bool? IsAutoVerify { get; set; }

        [JsonProperty("DESCRIPTION")]
        public string Description { get; set; }

        [JsonProperty("SOURCE_COMMENT")]
        public string SourceComment { get; set; }

        [JsonProperty("DESTINATION_COMMENT")]
        public string DestinationComment { get; set; }

        [JsonProperty("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

        [JsonProperty("MOBILE_NUMBER")]
        public string MobileNumber { get; set; }

        [JsonProperty("SENT_TO_CENTRALBANK_IBAN")]
        public string SentToCentralBankIban { get; set; }

        [JsonProperty("SOURCE_TM_BILL_NUMBER")]
        public string SourceTMBillNumber { get; set; }

        [JsonProperty("ASYNC_TRACKER_ID")]
        public string AsyncTrackerId { get; set; }

        [JsonProperty("IS_FROM_BOX")]
        public bool? IsFromBox { get; set; }

        [JsonProperty("IS_GROUP_CT")]
        public int IsGroupCT { get; set; }

        [JsonProperty("BRANCH_CODE")]
        public string BranchCode { get; set; }

        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("INSTRUCTION_IDENTIFICATION")]
        public string InstructionIdentification { get; set; }

        [JsonProperty("AMOUNT")]
        public Decimal Amount { get; set; }

        [JsonProperty("DEBTOR_NAME")]
        public string DebtorName { get; set; }

        [JsonProperty("DEBTOR_ADDRESS_LINE")]
        public string DebtorAddressLine { get; set; }

        [JsonProperty("DEBTOR_NATIONAL_CODE")]
        public string DebtorNationalCode { get; set; }

        [JsonProperty("DEBTOR_SHAHAB_CODE")]
        public string DebtorShahabCode { get; set; }

        [JsonProperty("DEBTOR_BRANCH_CODE")]
        public string DebtorBranchCode { get; set; }

        [JsonProperty("DEBTOR_TRANSACTION_CHANNEL")]
        public string DebtorTransactionChannel { get; set; }

        [JsonProperty("DEBTOR_IBAN")]
        public string DebtorIBAN { get; set; }

        [JsonProperty("CREDITOR_NAME")]
        public string CreditorName { get; set; }

        //[JsonProperty("CREDITOR_TRANSACTION_CHANNEL")]
        //public string CreditorTransactionChannel { get; set; }

        [JsonProperty("CREDITOR_IBAN")]
        public string CreditorIBAN { get; set; }

        [JsonProperty("COMMISSION_DEPOSIT_NUMBER")]
        public string CommissionDepositNumber { get; set; }

        [JsonProperty("REVERSIBLE")]
        public bool Reversible { get; set; } = true;

        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        private string detailType;

        [JsonProperty("DETAIL_TYPE")]
        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnumNew>(detailType, out var _detailType) ? _detailType.ToString() : "GPAC";
            set => detailType = value;
        }

        [JsonProperty("DEBTOR_CUSTOMER_NUMBER")]
        public string CustomerNumber { get; set; }

        [JsonProperty("DEBTOR_EMAIL")]
        public string Email { get; set; }

        [JsonProperty("DEBTOR_ADDRESS")]
        public string DebtorAddress { get; set; }

        [JsonProperty("DEBTOR_CHEQUE_NUMBER")]
        public string DebtorChequeNumber { get; set; }

        [JsonProperty("IP")]
        public string IP { get; set; }

        [JsonProperty("API_KEY")]
        public string ApiKey { get; set; }

        [JsonProperty("USER_NAME")]
        public string UserName { get; set; }

        [JsonProperty("DEBTOR_PERSONNEL_CODE")]
        public string PersonnelCode { get; set; }

        [JsonProperty("DESTINATION_BANK_CODE")]
        public string DestinationBankCode { get; set; }

        [JsonProperty("ITEM_USER_META_DATA")]
        public List<ExtraDetail> ItemUserMetaData { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<ExtraDetail> SystemMetaData { get; set; }

        [JsonProperty("POD_TOKEN")]
        public string PodToken { get; set; }

        [JsonProperty("DISCOUNT_PERCENT")]
        public int? DiscountPercent { get; set; }
        
        [JsonProperty("DOCUMENT_TYPE")]
        public string DocumentType { get; set; }
     
        [JsonProperty("PRODUCT_TYPE_CODE")]
        public string ProductTypeCode { get; set; }

        [JsonProperty("GUILD_CODE")]
        public string GuildCode { get; set; }

        [JsonProperty("WALLET")] 
        public string Wallet { get; set; }


        public static string CreateRequestModel(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var depositIban = dispatcherMessage.GetExtraValue<string>("DEPOSITIBAN");
            string sourceDepNum = string.Empty;
            if (depositIban != null) 
                sourceDepNum = depositIban;
            else 
                sourceDepNum = !string.IsNullOrEmpty(inputRequestModel.SourceDepNum) ? inputRequestModel.SourceDepNum : inputRequestModel.SenderReturnDepositNumber;

            var senderReturnDepositNumber = !string.IsNullOrEmpty(inputRequestModel.SenderReturnDepositNumber) ? inputRequestModel.SenderReturnDepositNumber : inputRequestModel.SourceDepNum;
            var commissionDepositNumber = !string.IsNullOrEmpty(inputRequestModel.CommissionDepositNumber) ? inputRequestModel.CommissionDepositNumber :
                (!string.IsNullOrEmpty(sourceDepNum) ? sourceDepNum : senderReturnDepositNumber);

            ClientMappingConfigModel config = CommonHelper.GetCoreConfigModel(dispatcherMessage, inputRequestModel, logger);
            var dateTime = Regex.Replace(inputRequestModel.TransactionDate, @"\s+", "");
            var transactionDate = Regex.Replace(dateTime, "[^.0-9]", "");

            var dueDate = transactionDate.Length > 8 ? PersianDateTimeHelper.Parse12Char(transactionDate).ToDateTime() : PersianDateTimeHelper.ParseShort(transactionDate).ToDateTime();
            var documenttype = dispatcherMessage.GetExtraValue<string>("DocumentType");
            return new OutputRequestModel
            {
                ReturnDepositNumber = senderReturnDepositNumber,
                DueDate = dueDate,
                IsAutoVerify = inputRequestModel.IsAutoVerify,
                Description = inputRequestModel.Description,
                SourceComment = inputRequestModel.SrcComment,
                DestinationComment = inputRequestModel.DestComment,
                PhoneNumber = inputRequestModel.PhoneNumber,
                MobileNumber = inputRequestModel.MobileNumber,
                SentToCentralBankIban = inputRequestModel.SentToCentralBankIban,
                SourceTMBillNumber = inputRequestModel.SourceTMBillNumber,
                AsyncTrackerId = inputRequestModel.AsyncTrackerId,
                IsFromBox = inputRequestModel.IsFromBox,
                IsGroupCT = inputRequestModel.IsRealGroupCT ? 2 : 1,
                BranchCode = inputRequestModel.DestinationIban.ToUpper().Replace("IR", "").Substring(5, 5),
                TransactionId = inputRequestModel.BaseTransactionId,
                InstructionIdentification = inputRequestModel.TransactionBillNumber,
                Amount = inputRequestModel.Amount,
                DebtorName = inputRequestModel.FullName,
                DebtorAddressLine = inputRequestModel.PostalCode,
                DebtorNationalCode = inputRequestModel.NationalCode,
                DebtorShahabCode = inputRequestModel.ShahabCode,
                DebtorBranchCode = config?.Branch,
                DebtorTransactionChannel = inputRequestModel.TransactionChannelType != null ? ((int)inputRequestModel.TransactionChannelType).ToString("D2") : "02",
                DebtorIBAN = sourceDepNum,
                CreditorName = inputRequestModel.RecieverFullName,
                CreditorIBAN = inputRequestModel.DestinationIban,
                CommissionDepositNumber = commissionDepositNumber,
                Reversible = inputRequestModel.Reversible,
                AccessToken = inputRequestModel.AccessToken,
                CustomerNumber = !string.IsNullOrEmpty(inputRequestModel.CustomerNumber) ? inputRequestModel.CustomerNumber : dispatcherMessage.GetExtraValue<string>("CUSTOMERNUMBER"),
                DetailType = inputRequestModel.DetailType,
                Email = inputRequestModel.Email,
                DebtorAddress = inputRequestModel.Address,
                DebtorChequeNumber = null,
                IP = config.Ip,
                ApiKey = config.ApiKey,
                UserName = config.Username,
                PersonnelCode = config.PersonnelCode,
                DestinationBankCode = inputRequestModel.DestBankCode,
                DiscountPercent = inputRequestModel.DiscountPercent.ToSafeInt() == 0 ? null : inputRequestModel.DiscountPercent.ToSafeInt(),
                PodToken = inputRequestModel.PodToken,
                DocumentType = !string.IsNullOrEmpty(documenttype)? documenttype : "",
                ItemUserMetaData = inputRequestModel.ItemUserMetaData?.Select(x => new ExtraDetail
                {
                    Key = x.Key,
                    Value = x.Value
                }).ToList(),
                SystemMetaData = inputRequestModel.SystemMetaData?.Select(x => new ExtraDetail
                {
                    Key = x.Key,
                    Value = x.Value
                }).ToList(),
                ProductTypeCode = inputRequestModel.ProductTypeCode,
                GuildCode = inputRequestModel.GuildCode,
                Wallet = inputRequestModel.Wallet,
            }.ToSafeJson();
        }

        public class ExtraDetail
        {
            [JsonProperty("KEY")]
            public string Key { get; set; }

            [JsonProperty("VALUE")]
            public string Value { get; set; }
        }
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