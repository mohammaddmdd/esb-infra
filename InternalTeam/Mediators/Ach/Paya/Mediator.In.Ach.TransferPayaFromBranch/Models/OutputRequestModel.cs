using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text.RegularExpressions;

namespace Mediator.In.Ach.TransferPayaFromBranch.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("ASYNC_TRACKER_ID")]
        public string AsyncTrackerId { get; set; }

        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        [JsonProperty("AMOUNT")]
        public Decimal Amount { get; set; }

        [JsonProperty("CREDITOR_IBAN")]
        public string CreditorIBAN { get; set; }

        [JsonProperty("CREDITOR_NAME")]
        public string CreditorName { get; set; }

        [JsonProperty("DUE_DATE")]
        public DateTime? DueDate { get; set; }

        [JsonProperty("DEBTOR_IBAN")]
        public string DebtorIBAN { get; set; }

        [JsonProperty("DEBTOR_DEPOSIT_NUMBER")]
        public string DebtorDepositNumber { get; set; }

        [JsonProperty("DESCRIPTION")]
        public string Description { get; set; }

        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("IS_AUTO_VERIFY")]
        public bool? IsAutoVerify { get; set; }

        [JsonProperty("SOURCE_COMMENT")]
        public string SourceComment { get; set; }

        private string detailType;

        [JsonProperty("DETAIL_TYPE")]
        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? _detailType.ToString() : "GPAC";
            set => detailType = value;
        }

        [JsonProperty("DESTINATION_COMMENT")]
        public string DestinationComment { get; set; }

        [JsonProperty("DEBTOR_NATIONAL_CODE")]
        public string DebtorNationalCode { get; set; }

        [JsonProperty("CREDITOR_NATIONAL_CODE")]
        public string CreditorNationalCode { get; set; }

        [JsonProperty("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

        [JsonProperty("MOBILE_NUMBER")]
        public string MobileNumber { get; set; }

        [JsonProperty("DEBTOR_ADDRESS")]
        public string DebtorAddress { get; set; }

        [JsonProperty("DEBTOR_EMAIL")]
        public string DebtorEmail { get; set; }

        [JsonProperty("DEBTOR_SHAHAB_CODE")]
        public string DebtorShahabCode { get; set; }

        [JsonProperty("CREDITOR_SHAHAB_CODE")]
        public string CreditorShahabCode { get; set; }

        [JsonProperty("DEBTOR_ADDRESS_LINE")]
        public string DebtorAddressLine { get; set; }

        [JsonProperty("CREDITOR_ADDRESS_LINE")]
        public string CreditorAddressLine { get; set; }

        [JsonProperty("REVERSIBLE")]
        public bool Reversible { get; set; }

        [JsonProperty("DEBTOR_BRANCH_CODE")]
        public string DebtorBranchCode { get; set; }

        [JsonProperty("CREDITOR_BRANCH_CODE")]
        public string CreditorBranchCode { get; set; }

        [JsonProperty("BRANCH_CODE")]
        public string BranchCode { get; set; }

        [JsonProperty("DEBTOR_NAME")]
        public string DebtorName { get; set; }

        [JsonProperty("INSTRUCTION_IDENTIFICATION")]
        public string InstructionIdentification { get; set; }

        [JsonProperty("RETURN_DEPOSIT_NUMBER")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty("DEBTOR_CUSTOMER_NUMBER")]
        public string DebtorCustomerNumber { get; set; }

        [JsonProperty("COMMISSION_DEPOSIT_NUMBER")]
        public string CommissionDepositNumber { get; set; }

        [JsonProperty("DESTINATION_BANK_CODE")]
        public string DestinationBankCode { get; set; }

        [JsonProperty("SOURCE_TM_BILL_NUMBER")]
        public string SourceTMBillNumber { get; set; }

        [JsonProperty("SENT_TO_CENTRALBANK_IBAN")]
        public string SentToCentralBankIban { get; set; }

        [JsonProperty("DEBTOR_TRANSACTION_CHANNEL")]
        public string DebtorTransactionChannel { get; set; }

        [JsonProperty("IS_FROM_BOX")]
        public bool? IsFromBox { get; set; }

        [JsonProperty("IS_GROUP_CT")]
        public int IsGroupCT { get; set; }

        [JsonProperty("DEBTOR_PERSONNEL_CODE")]
        public string DebtorPersonnelCode { get; set; }

        [JsonProperty("USER_NAME")]
        public string UserName { get; set; }

        [JsonProperty("DEBTOR_DEPOSIT_NAME")]
        public string DebtorDepositName { get; set; }

        [JsonProperty("PRODUCT_TYPE_CODE")]
        public string ProductTypeCode { get; set; }

        [JsonProperty("CONFIRMER_TOKEN")]
        public string ConfirmerToken { get; set; }

        [JsonProperty("ITEM_USER_META_DATA")]
        public List<ExtraDetail> ItemUserMetaData { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<ExtraDetail> SystemMetaData { get; set; }

        [JsonProperty("DISCOUNT_PERCENT")]
        public int? DiscountPercent { get; set; }

        [JsonProperty("CCY")]
        public string Ccy { get; } = "IRR";

        [JsonProperty("DEBTOR_COUNTRY")]
        public string DebtorCountry { get; } = "IR";

        [JsonProperty("CREDITOR_COUNTRY")]
        public string CreditorCountry { get; } = "IR";

        [JsonProperty("TRANSACTION_TYPE")]
        public string TransactionType { get; set; }

        [JsonProperty("CREDITOR_BIC")]
        public string CreditorBIC { get; set; }

        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string asyncTrackerId, string accessToken)
        {
            var senderReturnDepositNumber = !string.IsNullOrEmpty(inputRequestModel.SenderReturnDepositNumber) ? inputRequestModel.SenderReturnDepositNumber : inputRequestModel.SourceDepNum;
            var commissionDepositNumber = !string.IsNullOrEmpty(inputRequestModel.CommissionDepositNumber) ? inputRequestModel.CommissionDepositNumber : inputRequestModel.SourceDepNum;

            var dateTime = Regex.Replace(inputRequestModel.TransactionDate, @"\s+", "");
            var transactionDate = Regex.Replace(dateTime, "[^.0-9]", "");

            var dueDate = transactionDate.Length > 8 ? PersianDateTimeHelper.Parse12Char(transactionDate).ToDateTime() : PersianDateTimeHelper.ParseShort(transactionDate).ToDateTime();

            return new OutputRequestModel
            {
                AsyncTrackerId = asyncTrackerId,
                AccessToken = accessToken,
                Amount = inputRequestModel.Amount.ToSafeDecimal(),
                CreditorIBAN = inputRequestModel.DestinationIban,
                CreditorName = inputRequestModel.RecieverFullName,
                DueDate = dueDate,
                DebtorIBAN = inputRequestModel.SourceIban,
                DebtorDepositNumber = inputRequestModel.SourceDepNum,
                Description = inputRequestModel.Description,
                TransactionId = inputRequestModel.TransactionId,
                IsAutoVerify = true,
                SourceComment = inputRequestModel.SrcComment,
                DetailType = inputRequestModel.DetailType,
                DestinationComment = inputRequestModel.DestComment,
                DebtorNationalCode = inputRequestModel.NationalCode,
                CreditorNationalCode = inputRequestModel.DestNationalCode,
                PhoneNumber = inputRequestModel.PhoneNumber,
                MobileNumber = inputRequestModel.MobileNumber,
                DebtorAddress = inputRequestModel.Address,
                DebtorEmail = inputRequestModel.Email,
                DebtorShahabCode = inputRequestModel.ShahabCode,
                CreditorShahabCode = inputRequestModel.DestShahabCode,
                DebtorAddressLine = inputRequestModel.PostalCode,
                CreditorAddressLine = inputRequestModel.DestPostalCode,
                Reversible = !dispatcherMessage.Irreversible,
                DebtorBranchCode = inputRequestModel.SrcBranchCode,
                CreditorBranchCode = inputRequestModel.DestBranchCode,
                BranchCode = inputRequestModel.BranchCode,
                DebtorName = inputRequestModel.FullName,
                InstructionIdentification = inputRequestModel.TransactionBillNumber,
                ReturnDepositNumber = senderReturnDepositNumber,
                DebtorCustomerNumber = inputRequestModel.CustomerNumber,
                CommissionDepositNumber = commissionDepositNumber,
                DestinationBankCode = inputRequestModel.DestBankCode,
                SourceTMBillNumber = inputRequestModel.SourceTMBillNumber,
                SentToCentralBankIban = inputRequestModel.SentToCentralBankIban,
                DebtorTransactionChannel = inputRequestModel.TransactionChannelType,
                IsFromBox = inputRequestModel.IsFromBox,
                IsGroupCT = inputRequestModel.IsGroupCT.ToSafeBool() ? 2 : 1,
                DebtorPersonnelCode = inputRequestModel.PersonnelCode,
                UserName = inputRequestModel.UserName,
                DebtorDepositName = inputRequestModel.SrcDepositName,
                ProductTypeCode = inputRequestModel.ProductTypeCode,
                ConfirmerToken = inputRequestModel.ConfirmerToken,
                DiscountPercent = inputRequestModel.DiscountPercent,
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
                TransactionType = inputRequestModel.TransactionType,
                CreditorBIC = inputRequestModel.CreditorBIC
            }.ToSafeJson();
        }
    }
}
