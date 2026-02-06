using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CIF.GetCardInfo
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardInfoVO")]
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
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "cardGroupName")]
        public string CardGroupName { get; set; }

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
    public enum CMSCardStatusEnum
    {
        Enabled = 1,
        Disabled = 2,
        Hot = 3,
        Expired = 4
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
    public enum CMSCardTypeEnum
    {
        DebitCard = 1,
        CreditCard = 2,
        GiftCard = 3,
        BonCard = 4,
        CyberCard = 5,
        LoanCard = 6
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

}
