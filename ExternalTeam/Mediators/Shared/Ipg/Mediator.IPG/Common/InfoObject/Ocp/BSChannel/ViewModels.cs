using Newtonsoft.Json;
using System;
using System.ComponentModel;

namespace Fanap.IPG.Common.InfoObject.Ocp.BSChannel
{
    public class BsChannelTransactionResult
    {
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }
    }

    public enum BsChannelDocumentItemType { Deposit = 1, Account = 2, Topic = 3 }

    public enum CommissionAccountOwnerType
    {
        [Description("کاربر طرح")]
        Customer = 1,
        [Description("فروشگاه")]
        Merchant = 2,
        [Description("کارمزد بانک")]
        Commission = 3,
        [Description("لغو کارمزد بانک")]
        CommissionRefund = 4
    }


    public class BsChannelDocumentItem
    {

        public string Number { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public bool IsDebtor { get; set; }
        public BsChannelDocumentItemType Type { get; set; }

        [JsonIgnore]
        public CommissionAccountOwnerType OwnerType { get; set; }

    }

    public class MbsResponse
    {
        public int ResultCode { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public string Operation { get; set; }
    }


    /// <summary>
    /// BSChannelResult is the main class name which MBS team is using with Generic type and we can migrate all previously created non-generic MbsResponse type to this one
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class MbsResponse<T>
    {
        public int ResultCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        /// <summary>
        /// not sure to have any value and not used but have been seen in docs
        /// </summary>
        public string Operation { get; set; }
    }

    public class AddAssuranceMbsResponseData
    {
        public decimal? Amount { get; set; }//badaz yek modat .00 gereft va decimal shod az int64
        public long? AssuranceSerial { get; set; }
        public string Operation { get; set; }
    }


   

    public class SearchAssuranceMbsResponseData
    {
        /// <summary>
        /// ارزش وثیقه
        /// </summary>
        public long? MortgagePrice { get; set; }

        /// <summary>
        /// مبلغ ترهینی وثیقه
        /// </summary>
        public long? AssurancePrice { get; set; }

        public string CurrencySwiftCode { get; set; }
        public decimal? UsedMortgagePrice { get; set; }
    }


    /// <summary>
    /// response of GetCustomerInfo method of BSChannell
    /// </summary>
    /// 
    public class UserBranchAccessResult
    {
        public UserBranchAccessResult()
        {
            AccessType = OcpAccessType.SubPage;
        }

        /// <summary>
        /// first param of the main response from core  like اضافه کردن نوع تسهیلات
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// first param of the main response from core  like ModernBanking.AddLoanType
        /// </summary>
        public string Code { get; set; }


        #region Additoinal properties to manage page and levels which are later filled and joined to this core data
        public string PageUri { get; set; }
        public OcpAccessType AccessType { get; set; }
        #endregion
    }

    /// <summary>
    /// response of GetCustomerInfo method of BSChannell
    /// </summary>
    public class GetCustomerInfoResult
    {

        public string Number { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public string IdentificationNumber { get; set; }
        public bool IsMan { get; set; }
        public string BirthCertificationNumber { get; set; }
        public string BirthCertificationSerialNumber { get; set; }
        public string RegisterLocationCode { get; set; }
        public string BirthLocationCode { get; set; }
        public string FatherName { get; set; }
        public string BirthLocationName { get; set; }
        public string BirthDate { get; set; }
        public object Institution { get; set; }
        public bool IsReal { get; set; }
        public string[] Addresses { get; set; }
        public string EmailAddress { get; set; }
    }

    public partial class GetDepositAmountResult
    {
        public string DepositNumber { get; set; }
        public GetDepositAmount[] Amounts { get; set; }
        public GetDepositAmount[] WithdrawableAmounts { get; set; }
    }

    public partial class GetDepositAmount
    {
        public decimal Amount { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string CurrencyIsoCode { get; set; }
        public string CurrencyName { get; set; }
    }

    public class BankCommissionPaymentDetail
    {
        /// <summary>
        /// مبلغ باقی مونده که باید برای کارمزد بانک برداشته شود
        /// </summary>
        public decimal BankCommissionAmount { get; set; }

        /// <summary>
        /// usually merchant amount share 
        /// </summary>
        public decimal MainAmount { get; set; }
    }




}