

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CIF.GetCardBalanceFillAmount
{
    public class CardInfoVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "customerFullName")]
        public string CustomerFullName { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }
        [XmlElement(ElementName = "mainAccountNumber")]
        public string MainAccountNumber { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "nin")]
        public string Nin { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "mobile")]
        public string Mobile { get; set; }
        [XmlElement(ElementName = "cardType")]
        public string CardType { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
    }
    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
    public class CoreDepositResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public int RsCode { get; set; }
        public string IBan { get; internal set; }
        public string AccountType { get; set; }
    }
     
    public enum CardProduct
    {
        CASH_CARD = 1,
        CREDIT_CARD = 2,
        GIFT_CARD = 3,
        BON_CRAD = 4
    }

    public enum CustomerType
    {
        /// <remarks/>
        NULL,
        /// <remarks/>
        RealCustomer,
        /// <remarks/>
        LegalCustomer,
        /// <remarks/>
        ForeignLegalCustomer,
        /// <remarks/>
        ForeignRealCustomer,
    }

    public enum AccountType
    {
        /// <remarks/>
        OTHER,
        /// <remarks/>
        JARI_TALAEI,
        /// <remarks/>
        KOOTAH_MODDAT_ABER_BANK,
        /// <remarks/>
        GHARZOLHASANEH_ABER_BANK,
        /// <remarks/>
        SAFAR_CART,
        /// <remarks/>
        SAFAR_CART_HAMKAR,
        /// <remarks/>
        SANDOOGH_MEHR_REZA,
        /// <remarks/>
        GHARZOLHASANEH_TALAEI,
        /// <remarks/>
        JARI_TALAEI_DOLATI,
        /// <remarks/>
        JARI_TALAEI_AFSARAN_AMEL,
        /// <remarks/>
        BON_CART_HAMKAR,
        /// <remarks/>
        BON_CART_ENERGY_ATOMI,
        /// <remarks/>
        BON_CART_IRAN_KHODRO,
        /// <remarks/>
        GHARZOLHASANEH_DANESHAMOOZI,
        /// <remarks/>
        KOOTAH_MODDAT_SARBAZAN_NIROO_ENTEZAMI,
        /// <remarks/>
        BON_CART_KHABARNEGARAN,
        /// <remarks/>
        CART_GARDESHGARI_KHAREJI,
        /// <remarks/>
        BON_CART_OMIDBAKHSHAN_HAYAT,
        /// <remarks/>
        CART_ETEBARI,
        /// <remarks/>
        BON_CART_TAAVONI_NEMOONEH_SABZ_SADRA,
        /// <remarks/>
        KOOTAH_MODDAT_IRAN_KHODRO,
        /// <remarks/>
        CART_HADIEYH,
        /// <remarks/>
        CART_HADIEYH_IARN_KHODRO,
        /// <remarks/>
        BON_CART_TABLIGHAT_RAVABET_OMOOMI,
        /// <remarks/>
        CART_EDALAT,
        /// <remarks/>
        BON_CART_EDAREH_KOL_MANABE_TABIEI_GHAZVIN,
        /// <remarks/>
        BON_CART_MOHEMMAT_SAZI,
        /// <remarks/>
        BON_CART_SHERKAT_KAVIR_TIER,
        /// <remarks/>
        JARI_ASHKHAS,
        /// <remarks/>
        JARI_DOLATI,
        /// <remarks/>
        JARI_NAMAYANDEGI,
        /// <remarks/>
        SEPORDEH_KOOTAH_MODDAT,
        /// <remarks/>
        GHARZOLHASANEH_AADI,
        /// <remarks/>
        GHARZOLHASANEH_DAR_GARDESH,
        /// <remarks/>
        GHARZOLHASANEH_JAVANAN,
        /// <remarks/>
        GHARZOLHASANEH_VIZHEH,
        /// <remarks/>
        GHARZOLHASANEH_MEHRE_REZA,
        /// <remarks/>
        HESABE_BANKHA_NAZD_MA,
        /// <remarks/>
        HASEB_JARI_RAKED,
        /// <remarks/>
        GHARZOLHASANEH_PASANDAZ_HOGHOOGHI,
        /// <remarks/>
        JARI_MOASSESAT_ETEBARI,
        /// <remarks/>
        GHARZOLHASANEH_VIZHEH_MASRAF_NASHODE,
        /// <remarks/>
        HASEB_JARI_ETEBARI,
        /// <remarks/>
        BON_KART_AYANDEH_ANDISH_NEGAR,
        /// <remarks/>
        BON_KART_SIMAN_ILAM,
        /// <remarks/>
        GHARZOLHASANEH_JARI,
        /// <remarks/>
        BON_KART_BONYAN_TOSEE_VA_OMRAN_HADI,
        /// <remarks/>
        HESAB_TASVIEH,
        /// <remarks/>
        BON_KART_ZIARATI_NAJI_SAFAR,
        /// <remarks/>
        BON_KART_SAYER,
        /// <remarks/>
        JARI_TALAEE_BANKHA,
        /// <remarks/>
        JARI_TALAEE_MOASSESAT_ETEBARI_GHEYREBANKI,
        /// <remarks/>
        BOLAND_MODDAT,
        /// <remarks/>
        BOLAND_MODDAT_SAMAN,
        /// <remarks/>
        KOOTAH_MODDAT_VIZHEH,
        /// <remarks/>
        KOOTAH_MODDAT_VIZHEH_SAMAN,
        /// <remarks/>
        TAMIN_AATIEH,
        /// <remarks/>
        MOSTAMERRI_MADAMOLOMR,
        /// <remarks/>
        ABER_BANK_TALAEI,
        /// <remarks/>
        HAMSAR_KART,
        /// <remarks/>
        KHOOSHE_ZARIN,
        /// <remarks/>
        KOOTAH_MODDAT_ABER_BANK_SEPID_SEPAH,
        /// <remarks/>
        SEPORDEH_KOOTAH_MODDAT_YAS,
        /// <remarks/>
        JARI_TADBIR,
        /// <remarks/>
        KOOTAH_MODDAT_TADBIR,
        /// <remarks/>
        BOLAND_MODDAT_YEK_SALEH,
        /// <remarks/>
        SEPORDE_SARMAYEH_BOLAND_MODDAT_4_SALEH,
        /// <remarks/>
        RALI_CART_KISH_SEPAH,
        /// <remarks/>
        KOOTAH_MODDAT_ABER_BANK_CART_MORABEHEH,
        /// <remarks/>
        TOURIST_CART,
        /// <remarks/>
        GHARZOLHASANEH_SEPID_SEPAH,
        /// <remarks/>
        HESAB_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ,
        /// <remarks/>
        KOOTAH_MODDAT_ABER_BANK_ZENDANIAN,
        /// <remarks/>
        SEPORDEH_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ,
        /// <remarks/>
        SEPORDEH_BOLAND_MODDAT_YEK_SALEH_OMID,
        /// <remarks/>
        TASVIEH_CART_KHARID_SEPAH,
        /// <remarks/>
        SEPORDE_SARMAYEH_BOLAND_MODDAT_5_SALEH,
        /// <remarks/>
        CART_REFAHI_VEZART_OMOOR_KHAREJEH,
        /// <remarks/>
        ABER_BANK_TALAEI_SOLDIERS,
        /// <remarks/>
        GHARZOLHASANEH_SOLDIERS,
        /// <remarks/>
        KOOTAH_MODDAT_SOLDIERS,
        /// <remarks/>
        SEPORDE_KOOTAH_MODDAT_OFOGH,
        /// <remarks/>
        JARI_BARAN,
        /// <remarks/>
        JARI_GHALB_SEFID,
        /// <remarks/>
        SEPORDE_SARMAYEH_BOLAND_MODDAT_1_SALEH,
        /// <remarks/>
        SEPORDE_SARMAYEH_KOOTAH_MODDAT_3_MAHE,
        /// <remarks/>
        SEPORDE_SARMAYEH_KOOTAH_MODDAT_4_MAHE,
        /// <remarks/>
        SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE,
        /// <remarks/>
        SEPORDE_SARMAYEH_KOOTAH_MODDAT_9_MAHE,
        /// <remarks/>
        SEPORDE_SARMAYEH_BOLAND_MODDAT_2_SALEH,
        /// <remarks/>
        SEPORDE_SARMAYEH_BOLAND_MODDAT_3_SALEH,
        /// <remarks/>
        SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE_2,
        /// <remarks/>
        SEPORDE_SARMAYEH_KOOTAH_MODDAT_COMPANY_PARDAKHT_YAR,
        /// <remarks/>
        SEPAH_INTERFACE_ACCOUNT,
        /// <remarks/>
        SAYER_BANKHA,
    }

    public enum SepahCardStatusEnum
    {
        COLD,
        HOT,
        INACTIVE,
        INTERNET_BLOCKED,
        WARM,
        REVOKED
    }

    public enum SepahCardProductEnum
    {
        CASH_CARD,
        BON_CRAD,
        SAFAR_CARD,
        GIFT_CARD,
        CREDIT_CARD,
        CREDIT_GOLD_CARD,
        GIFT_CARD_STATIC_PIN,
        PRISONER_CARD,
        MINISTRY_OF_FOREIGN_AFFAIRS_WELFARE_CARD,
        CREDIT_CARD_AVANEGAR,
        SEPAH_SHOPPING_CARD_AVANEGAR
    }

    public enum CMSCardTypeEnum
    {
        DebitCard = 1,
        CreditCard = 2,
        GiftCard = 3,
        BonCard = 4,
        CyberCard = 5,
        LoanCard = 6
    }

    public enum CMSCardStatusEnum
    {
        Enabled = 1,
        Disabled = 2,
        Hot = 3,
        Expired = 4
    }
          [XmlRoot(ElementName = "depositType")]
        public class DepositType
        {
            [XmlElement(ElementName = "number")]
            public string Number { get; set; }
            [XmlElement(ElementName = "title")]
            public string Title { get; set; }
            [XmlElement(ElementName = "depositTypeKind")]
            public string DepositTypeKind { get; set; }
            [XmlElement(ElementName = "isSpecial")]
            public string IsSpecial { get; set; }
            [XmlElement(ElementName = "withdrawRight")]
            public string WithdrawRight { get; set; }
            [XmlElement(ElementName = "depositRight")]
            public string DepositRight { get; set; }
            [XmlElement(ElementName = "canOverWithdraw")]
            public string CanOverWithdraw { get; set; }
            [XmlElement(ElementName = "hasSupporter")]
            public string HasSupporter { get; set; }
            [XmlElement(ElementName = "canOpenDeposit")]
            public string CanOpenDeposit { get; set; }
            [XmlElement(ElementName = "isExternal")]
            public string IsExternal { get; set; }
            [XmlElement(ElementName = "parentNumber")]
            public string ParentNumber { get; set; }
            [XmlElement(ElementName = "rsCode")]
            public string RsCode { get; set; }
            [XmlElement(ElementName = "transactionCode")]
            public string TransactionCode { get; set; }
            [XmlElement(ElementName = "otherValues")]
            public string OtherValues { get; set; }
            [XmlElement(ElementName = "errorMessage")]
            public string ErrorMessage { get; set; }
            [XmlElement(ElementName = "responseTimeMillis")]
            public string ResponseTimeMillis { get; set; }
            [XmlElement(ElementName = "requestId")]
            public string RequestId { get; set; }
        }

        [XmlRoot(ElementName = "currencyVO")]
        public class CurrencyVO
        {
            [XmlElement(ElementName = "currencyName")]
            public string CurrencyName { get; set; }
            [XmlElement(ElementName = "currencyISOCode")]
            public string CurrencyISOCode { get; set; }
            [XmlElement(ElementName = "currencySwiftCode")]
            public string CurrencySwiftCode { get; set; }
        }

        [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public class TransferMoneyReturnVO
        {
            [XmlElement(ElementName = "depositNumber")]
            public string DepositNumber { get; set; }
            [XmlElement(ElementName = "depositType")]
            public DepositType DepositType { get; set; }
            [XmlElement(ElementName = "currentAmount")]
            public string CurrentAmount { get; set; }
            [XmlElement(ElementName = "currentWithdrawableAmount")]
            public string CurrentWithdrawableAmount { get; set; }
            [XmlElement(ElementName = "currencyVO")]
            public CurrencyVO CurrencyVO { get; set; }
            [XmlElement(ElementName = "rsCode")]
            public string RsCode { get; set; }
            [XmlElement(ElementName = "transactionCode")]
            public string TransactionCode { get; set; }
            [XmlElement(ElementName = "otherValues")]
            public otherValues OtherValues { get; set; }
            [XmlElement(ElementName = "errorMessage")]
            public string ErrorMessage { get; set; }
            [XmlElement(ElementName = "responseTimeMillis")]
            public string ResponseTimeMillis { get; set; }
            [XmlElement(ElementName = "requestDateTime")]
            public string RequestDateTime { get; set; }
            [XmlElement(ElementName = "responseDateTime")]
            public string ResponseDateTime { get; set; }
        }

        // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
        public partial class otherValues
        {
            public string GetValue(string name)
            {
                return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                    ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                    : "";
            }
            private otherValuesEntry[] entryField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("entry")]
            public otherValuesEntry[] entry
            {
                get
                {
                    return this.entryField;
                }
                set
                {
                    this.entryField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        public partial class otherValuesEntry
        {

            private string[] stringField;

            private object nullField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("string")]
            public string[] @string
            {
                get
                {
                    return this.stringField;
                }
                set
                {
                    this.stringField = value;
                }
            }

            /// <remarks/>
            public object @null
            {
                get
                {
                    return this.nullField;
                }
                set
                {
                    this.nullField = value;
                }
            }
        }

        [XmlRoot(ElementName = "list")]
        public class ResponseModel
        {
            [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
            public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
        }

        [XmlRoot(ElementName = "entry")]
        public class Entry
        {
            [XmlElement(ElementName = "string")]
            public List<string> String { get; set; }
        }

}
