using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.CI.VerifyShetabCardStart
{

    public class Request
    {
        public Request(XElement element)
        {
            AcquiringInstitutionCountryCode = element.GetXmlPropValue("acquiringInstitutionCountryCode");
            CardAcceptorCity = element.GetXmlPropValue("cardAcceptorCity");
            CardAcceptorCityName = element.GetXmlPropValue("cardAcceptorCityName");
            CardAcceptorCountry = element.GetXmlPropValue("cardAcceptorCountry");
            CardAcceptorIdentificationCode = element.GetXmlPropValue("cardAcceptorIdentificationCode");
            CardAcceptorName = element.GetXmlPropValue("cardAcceptorName");
            CardAcceptorState = element.GetXmlPropValue("cardAcceptorState");
            CardCapturable = element.GetXmlPropValue("cardCapturable");
            CardEntryMode = element.GetXmlPropValue("cardEntryMode");
            CardNumber = element.GetXmlPropValue("cardNumber");
            CardPassword = element.GetXmlPropValue("cardPassword");
            ClientIP = element.GetXmlPropValue("clientIP");
            ClientPhoneNumber = element.GetXmlPropValue("clientPhoneNumber");
            ConfirmType = element.GetXmlPropValue("confirmType");
            ContactInformation = element.GetXmlPropValue("contactInformation");
            CryptographyMethod = element.GetXmlPropValue("cryptographyMethod");
            CryptographyType = element.GetXmlPropValue("cryptographyType");
            Currency = element.GetXmlPropValue("currency");
            Cvv2 = element.GetXmlPropValue("cvv2");
            ExpireDate = element.GetXmlPropValue("expireDate");
            LocalDate = element.GetXmlPropValue("localDate");
            LocalTime = element.GetXmlPropValue("localTime");
            MerchantCategoryCode = element.GetXmlPropValue("merchantCategoryCode");
            MessageAuthenticationType = element.GetXmlPropValue("messageAuthenticationType");
            NetworkCommunicationType = element.GetXmlPropValue("networkCommunicationType");
            OsName = element.GetXmlPropValue("osName");
            OsVersion = element.GetXmlPropValue("osVersion");
            PinEntryMode = element.GetXmlPropValue("pinEntryMode");
            PointOfServiceCondition = element.GetXmlPropValue("pointOfServiceCondition");
            PointOfServiceLanguage = element.GetXmlPropValue("pointOfServiceLanguage");
            PointOfServicePINcaptureLength = element.GetXmlPropValue("pointOfServicePINcaptureLength");
            PostalCode = element.GetXmlPropValue("postalCode");
            Rrn = element.GetXmlPropValue("rrn");
            TerminalIdentification = element.GetXmlPropValue("terminalIdentification");
            TransactionDate = element.GetXmlPropValue("transactionDate");
            TransactionTime = element.GetXmlPropValue("transactionTime");
        }

        public bool IsBadRequest()
        {
            return
                   string.IsNullOrWhiteSpace(AcquiringInstitutionCountryCode) || !Enum.IsDefined(typeof(Country), AcquiringInstitutionCountryCode)
                   || string.IsNullOrWhiteSpace(CardAcceptorCity) || !Enum.IsDefined(typeof(City), CardAcceptorCity)
                   || string.IsNullOrWhiteSpace(CardAcceptorCityName)
                   || string.IsNullOrWhiteSpace(CardAcceptorCountry) || !Enum.IsDefined(typeof(Country), CardAcceptorCountry)
                   || string.IsNullOrWhiteSpace(CardAcceptorIdentificationCode)
                   || string.IsNullOrWhiteSpace(CardAcceptorName)
                   || string.IsNullOrWhiteSpace(CardAcceptorState) || !Enum.IsDefined(typeof(Province), CardAcceptorState)
                   || string.IsNullOrWhiteSpace(CardCapturable)
                   || string.IsNullOrWhiteSpace(CardEntryMode) || !Enum.IsDefined(typeof(CardEntryMode), CardEntryMode)
                   || string.IsNullOrWhiteSpace(CardNumber)
                   || string.IsNullOrWhiteSpace(CardPassword)
                   || string.IsNullOrWhiteSpace(ClientIP)
                   || string.IsNullOrWhiteSpace(ClientPhoneNumber)
                   || string.IsNullOrWhiteSpace(ConfirmType) || !Enum.IsDefined(typeof(ConfirmType), ConfirmType)
                   || string.IsNullOrWhiteSpace(ContactInformation)
                   || string.IsNullOrWhiteSpace(CryptographyMethod) || !Enum.IsDefined(typeof(CryptographyMethod), CryptographyMethod)
                   || string.IsNullOrWhiteSpace(CryptographyType) || !Enum.IsDefined(typeof(CryptographyType), CryptographyType)
                   || string.IsNullOrWhiteSpace(Currency)|| !Enum.IsDefined(typeof(Currency), Currency)
                   || string.IsNullOrWhiteSpace(Cvv2) 
                   || string.IsNullOrWhiteSpace(ExpireDate)
                   || string.IsNullOrWhiteSpace(LocalDate)
                   || string.IsNullOrWhiteSpace(LocalTime)
                   || string.IsNullOrWhiteSpace(MerchantCategoryCode)
                   || string.IsNullOrWhiteSpace(MessageAuthenticationType) || !Enum.IsDefined(typeof(MessageAuthenticationType), MessageAuthenticationType)
                   || string.IsNullOrWhiteSpace(NetworkCommunicationType) || !Enum.IsDefined(typeof(NetworkCommunicationType), NetworkCommunicationType)
                   || string.IsNullOrWhiteSpace(OsName)
                   || string.IsNullOrWhiteSpace(OsVersion)
                   || string.IsNullOrWhiteSpace(PinEntryMode) || !Enum.IsDefined(typeof(PinEntryMode), PinEntryMode)
                   || string.IsNullOrWhiteSpace(PointOfServiceCondition) || !Enum.IsDefined(typeof(PointOfServiceCondition), PointOfServiceCondition)
                   || string.IsNullOrWhiteSpace(PointOfServiceLanguage) || !Enum.IsDefined(typeof(PointOfServiceLanguage), PointOfServiceLanguage)
                   || string.IsNullOrWhiteSpace(PointOfServicePINcaptureLength)
                   || string.IsNullOrWhiteSpace(PostalCode)
                   || string.IsNullOrWhiteSpace(Rrn)
                   || string.IsNullOrWhiteSpace(TerminalIdentification)
                   || string.IsNullOrWhiteSpace(TransactionDate)
                   || string.IsNullOrWhiteSpace(TransactionTime)
                ;

        }



        public string AcquiringInstitutionCountryCode { get; set; }
        public string CardAcceptorCity { get; set; }
        public string CardAcceptorCityName { get; set; }
        public string CardAcceptorCountry { get; set; }
        public string CardAcceptorIdentificationCode { get; set; }
        public string CardAcceptorName { get; set; }
        public string CardAcceptorState { get; set; }
        public string CardCapturable { get; set; }
        public string CardEntryMode { get; set; }
        public string CardNumber { get; set; }
        public string CardPassword { get; set; }
        public string ClientIP { get; set; }
        public string ClientPhoneNumber { get; set; }
        public string ConfirmType { get; set; }
        public string ContactInformation { get; set; }
        public string CryptographyMethod { get; set; }
        public string CryptographyType { get; set; }
        public string Currency { get; set; }
        public string Cvv2 { get; set; }
        public string ExpireDate { get; set; }
        public string LocalDate { get; set; }
        public string LocalTime { get; set; }
        public string MerchantCategoryCode { get; set; }
        public string MessageAuthenticationType { get; set; }
        public string NetworkCommunicationType { get; set; }
        public string OsName { get; set; }
        public string OsVersion { get; set; }
        public string PinEntryMode { get; set; }
        public string PointOfServiceCondition { get; set; }
        public string PointOfServiceLanguage { get; set; }
        public string PointOfServicePINcaptureLength { get; set; }
        public string PostalCode { get; set; }

        public string Rrn { get; set; }
        public string TerminalIdentification { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }

    }

    public enum ConfirmType
    {

        /// <remarks/>
        STATIC_PIN,

        /// <remarks/>
        EMAIL,

        /// <remarks/>
        SMS,

        /// <remarks/>
        IVR,

        /// <remarks/>
        OTP,

        /// <remarks/>
        PKI,

        /// <remarks/>
        SOFT_OTP,

        /// <remarks/>
        DELEGATION,

        /// <remarks/>
        NOT_CHANGE,

        /// <remarks/>
        NOT_ALLOWED,

        /// <remarks/>
        OTP_SIM,

        /// <remarks/>
        WITHOUT_CONFIRM,

        /// <remarks/>
        USSD_TOTP,

        /// <remarks/>
        SMS_TOTP,

        /// <remarks/>
        ATM_TOTP,
    }

    public enum Currency
    {

        /// <remarks/>
        IRR,
    }
    public enum Country
    {

        /// <remarks/>
        AFGHANISTAN,

        /// <remarks/>
        IRAN,
    }

    public enum Province
    {

        /// <remarks/>
        UNKNOWN,

        /// <remarks/>
        MARKAZI,

        /// <remarks/>
        GILAN,

        /// <remarks/>
        MAZANDARAN,

        /// <remarks/>
        AZARBAIJAN_SHARGHI,

        /// <remarks/>
        AZARBAIJAN_GHAIBI,

        /// <remarks/>
        KERMANSHAH,

        /// <remarks/>
        KHUZESTAN,

        /// <remarks/>
        FARS,

        /// <remarks/>
        KERMAN,

        /// <remarks/>
        KHORASAN,

        /// <remarks/>
        ESFAHAN,

        /// <remarks/>
        SISTAN_AND_BALUCHESTAN,

        /// <remarks/>
        KURDISTAN,

        /// <remarks/>
        HAMEDAN,

        /// <remarks/>
        LORESTAN,

        /// <remarks/>
        BUSHEHR,

        /// <remarks/>
        HORMOZGAN,

        /// <remarks/>
        YAZD,

        /// <remarks/>
        ZANJAN,

        /// <remarks/>
        CHAHAR_MAHAL_BAKHTIARI,

        /// <remarks/>
        SEMNAN,

        /// <remarks/>
        KOHGILOYEH_AND_BOYERAHMAD,

        /// <remarks/>
        ILAM,

        /// <remarks/>
        TEHRAN,

        /// <remarks/>
        ARDEBIL,

        /// <remarks/>
        QOM,

        /// <remarks/>
        GOLESTAN,

        /// <remarks/>
        QAZVIN,

        /// <remarks/>
        KHORASAN_SHOMALI,

        /// <remarks/>
        KHORASAN_RAZAVI,

        /// <remarks/>
        KHORASAN_JONUBI,

        /// <remarks/>
        ALBORZ,
    }
    public enum City
    {

        /// <remarks/>
        UNKNOWN,

        /// <remarks/>
        TEHRAN,

        /// <remarks/>
        DAMAVAND,

        /// <remarks/>
        VARAMIN,

        /// <remarks/>
        SHEMIRANAT,

        /// <remarks/>
        RAY,

        /// <remarks/>
        SHAHRIAR,

        /// <remarks/>
        ESLAMSHAHR,

        /// <remarks/>
        PAKDASHT,

        /// <remarks/>
        ROBATKARIM,

        /// <remarks/>
        FIRUZKUH,

        /// <remarks/>
        CAN,

        /// <remarks/>
        PARDIS,

        /// <remarks/>
        GHODS,

        /// <remarks/>
        QARCHAK,

        /// <remarks/>
        MALARD,

        /// <remarks/>
        BAHARESTAN,

        /// <remarks/>
        PISHVA,

        /// <remarks/>
        NAZARABAD,

        /// <remarks/>
        HASHTGERD,

        /// <remarks/>
        KUHSAR,

        /// <remarks/>
        CHAHARBAGH,

        /// <remarks/>
        TALEQAN,

        /// <remarks/>
        ESHTEHARD,

        /// <remarks/>
        KAMALSHAHR,

        /// <remarks/>
        GARMDARREH,

        /// <remarks/>
        MAHDASHT,

        /// <remarks/>
        MOHAMMADSHAHR,

        /// <remarks/>
        MESHGINSHAHR,

        /// <remarks/>
        FARDIS,

        /// <remarks/>
        KARAJ,

        /// <remarks/>
        YAZD,

        /// <remarks/>
        ARDAKAN_YAZD,

        /// <remarks/>
        TAFT,

        /// <remarks/>
        BAFGH,

        /// <remarks/>
        MEHRIZ,

        /// <remarks/>
        MEYBOD,

        /// <remarks/>
        ABARKUH,

        /// <remarks/>
        HERAT,

        /// <remarks/>
        ASHKEZAR,

        /// <remarks/>
        BEHABAD,

        /// <remarks/>
        KHATAM,

        /// <remarks/>
        SADOUGH,

        /// <remarks/>
        Charuymaqh,

        /// <remarks/>
        KhodaAfarin,

        /// <remarks/>
        JOLFA,

        /// <remarks/>
        VARZAQAN,

        /// <remarks/>
        MALEKAN,

        /// <remarks/>
        AJABSHIR,

        /// <remarks/>
        Qarah_Aghaj,

        /// <remarks/>
        JOLFA_HADISHAHR,

        /// <remarks/>
        Osku,

        /// <remarks/>
        AZARSHAHR,

        /// <remarks/>
        TABRIZ,

        /// <remarks/>
        MIANEH,

        /// <remarks/>
        AHAR,

        /// <remarks/>
        HASHTRUD,

        /// <remarks/>
        BONAB,

        /// <remarks/>
        SHABESTAR,

        /// <remarks/>
        BOSTANABAD,

        /// <remarks/>
        KALEYBAR,

        /// <remarks/>
        HERIS,

        /// <remarks/>
        SARAB,

        /// <remarks/>
        MARAND,

        /// <remarks/>
        MANTEGHE_AZAD_ARAS,

        /// <remarks/>
        MARAGHEH,

        /// <remarks/>
        NAQADEH,

        /// <remarks/>
        URMIA,

        /// <remarks/>
        PIRANSHAHR,

        /// <remarks/>
        MAKU,

        /// <remarks/>
        AZARBAIJANGHAIBI_SARDASHT,

        /// <remarks/>
        OSHNAVIEH,

        /// <remarks/>
        SIAH_CHESHMEH,

        /// <remarks/>
        QARAH_ZIA_OD_DIN,

        /// <remarks/>
        POLDASHT,

        /// <remarks/>
        SHOWT,

        /// <remarks/>
        BAZARGAN,

        /// <remarks/>
        MANTAGHE_AZAD_MAKU,

        /// <remarks/>
        KHOY,

        /// <remarks/>
        SALMAS,

        /// <remarks/>
        BUKAN,

        /// <remarks/>
        SHAHIN_DEZH,

        /// <remarks/>
        TAKAB,

        /// <remarks/>
        MAHABAD,

        /// <remarks/>
        MIANDOAB,

        /// <remarks/>
        CHALDORAN,

        /// <remarks/>
        CHAIPAREH,

        /// <remarks/>
        KOOSAR,

        /// <remarks/>
        SAREYN,

        /// <remarks/>
        MUGAN,

        /// <remarks/>
        ARDEBIL_MESHGINSHAHR,

        /// <remarks/>
        ARDABIL,

        /// <remarks/>
        BILEH_SAVAR,

        /// <remarks/>
        PARSABAD,

        /// <remarks/>
        KIVI,

        /// <remarks/>
        GERMI,

        /// <remarks/>
        NAMIN,

        /// <remarks/>
        NIR,

        /// <remarks/>
        KHALKHAL,

        /// <remarks/>
        KASHAN,

        /// <remarks/>
        KHUR_AND_BIABANAK,

        /// <remarks/>
        FULADSHAHR,

        /// <remarks/>
        BUIN_VA_MIANDASHT,

        /// <remarks/>
        SHAHREZA,

        /// <remarks/>
        ESFAHAN,

        /// <remarks/>
        KHANSAR,

        /// <remarks/>
        GOLPAYEGAN,

        /// <remarks/>
        NATANZ,

        /// <remarks/>
        NAIN,

        /// <remarks/>
        LENJAN_ZARINSHAHR,

        /// <remarks/>
        ARAN_VA_BIDGOL,

        /// <remarks/>
        ESFAHAN_DOULATABAD,

        /// <remarks/>
        FARIDAN_DARAN,

        /// <remarks/>
        ARDESTAN,

        /// <remarks/>
        SEMIROM,

        /// <remarks/>
        TIRAN,

        /// <remarks/>
        FEREYDUNSHAHR,

        /// <remarks/>
        FALAVARJAN,

        /// <remarks/>
        KHOMEYNISHAHR,

        /// <remarks/>
        SHAHINSHAHR_VA_MEYMEH,

        /// <remarks/>
        MOBARAKEH,

        /// <remarks/>
        CHADEGAN,

        /// <remarks/>
        DEHAQAN,

        /// <remarks/>
        NAJAFABABD,

        /// <remarks/>
        BORKHAR,

        /// <remarks/>
        ILAM,

        /// <remarks/>
        DEHLORAN,

        /// <remarks/>
        MEHRAN,

        /// <remarks/>
        DARREHSHAHR,

        /// <remarks/>
        CHARDAVOL_SARABLEH,

        /// <remarks/>
        ABDANAN,

        /// <remarks/>
        IVAN,

        /// <remarks/>
        ARAKVAZ,

        /// <remarks/>
        BADREH,

        /// <remarks/>
        SIRVAN_LUMAR,

        /// <remarks/>
        MALEKSHAHI,

        /// <remarks/>
        ASALUYEH,

        /// <remarks/>
        GANAVEH,

        /// <remarks/>
        KANGAN,

        /// <remarks/>
        DAYYER,

        /// <remarks/>
        DASHTI_KHORMOJ,

        /// <remarks/>
        TANGESTAN_AHRAM,

        /// <remarks/>
        BUSHEHR,

        /// <remarks/>
        JAM,

        /// <remarks/>
        DASHTESTAN_BORAZJAN,

        /// <remarks/>
        DEYLAM_BANDARDEYLAM,

        /// <remarks/>
        KHARK,

        /// <remarks/>
        KOOHRANG,

        /// <remarks/>
        KIAR,

        /// <remarks/>
        BEN,

        /// <remarks/>
        SAMAN,

        /// <remarks/>
        SHALAMAZAR,

        /// <remarks/>
        CHELGARD,

        /// <remarks/>
        ARDAL,

        /// <remarks/>
        SHAHREKORD,

        /// <remarks/>
        BORUJEN,

        /// <remarks/>
        FARSAN,

        /// <remarks/>
        LORDEGAN,

        /// <remarks/>
        BIRJAND,

        /// <remarks/>
        ASADIYEH,

        /// <remarks/>
        SARBISHEH,

        /// <remarks/>
        SARAYAN,

        /// <remarks/>
        FERDOWS,

        /// <remarks/>
        BOSHRUYEH,

        /// <remarks/>
        KHUSF,

        /// <remarks/>
        ZIRKUH_HAJJIABAD,

        /// <remarks/>
        Nehbandan,

        /// <remarks/>
        TABAS,

        /// <remarks/>
        QAEN,

        /// <remarks/>
        DARMIAN,

        /// <remarks/>
        KHOSHAB,

        /// <remarks/>
        ZAVEH,

        /// <remarks/>
        TAYBAD,

        /// <remarks/>
        BARDASKAN,

        /// <remarks/>
        KHORASAN_RAZAVI_DOLATABAD,

        /// <remarks/>
        FEYZABAD,

        /// <remarks/>
        ROSHTKHAR,

        /// <remarks/>
        JOGHATAI,

        /// <remarks/>
        JOVEYN_NEQAB,

        /// <remarks/>
        KHALILABAD,

        /// <remarks/>
        BAJESTAN,

        /// <remarks/>
        SHANDIZ,

        /// <remarks/>
        KALAT,

        /// <remarks/>
        FIRUZEH,

        /// <remarks/>
        BAKHARZ,

        /// <remarks/>
        SOLTANABAD,

        /// <remarks/>
        SARAKHS,

        /// <remarks/>
        FARIMAN,

        /// <remarks/>
        CHENARAN,

        /// <remarks/>
        KHAF,

        /// <remarks/>
        BINALOOD,

        /// <remarks/>
        MASHHAD,

        /// <remarks/>
        TORBATJAM,

        /// <remarks/>
        GONABAD,

        /// <remarks/>
        KASHMAR,

        /// <remarks/>
        DARGAZ,

        /// <remarks/>
        MAHVELAT,

        /// <remarks/>
        NISHAPUR,

        /// <remarks/>
        TORBATEHEYDARIEH,

        /// <remarks/>
        QUCHAN,

        /// <remarks/>
        SABZEVAR,

        /// <remarks/>
        DAVARZAN,

        /// <remarks/>
        RAZ_AND_JARGALAN,

        /// <remarks/>
        SHIRVAN,

        /// <remarks/>
        JAJARM,

        /// <remarks/>
        GARMEH,

        /// <remarks/>
        ASHKHANEH,

        /// <remarks/>
        FARUJ,

        /// <remarks/>
        MANEH_AND_SAMALQAN,

        /// <remarks/>
        BOJNORD,

        /// <remarks/>
        ESFARAYEN,

        /// <remarks/>
        ANDIKA,

        /// <remarks/>
        BAVI,

        /// <remarks/>
        KHORRAMSHAHR,

        /// <remarks/>
        KHORAMSHAHR_MINOOISLAND,

        /// <remarks/>
        ABADAN,

        /// <remarks/>
        MOLLASANI,

        /// <remarks/>
        HAMIDIYEH,

        /// <remarks/>
        KARUN,

        /// <remarks/>
        DEZFUL,

        /// <remarks/>
        RAMSHIR,

        /// <remarks/>
        GOTVAND,

        /// <remarks/>
        QALEHYE_KHVAJEH,

        /// <remarks/>
        LALY,

        /// <remarks/>
        HENDIJAN,

        /// <remarks/>
        BANDAR_EMAM_KHOMEYNI,

        /// <remarks/>
        AHVAZ,

        /// <remarks/>
        SHUSH_HAFTTEPE,

        /// <remarks/>
        DASHTAZADEGAN_SUSANGERD,

        /// <remarks/>
        MASJED_SOLEYMAN,

        /// <remarks/>
        OMIDIYEH,

        /// <remarks/>
        SHUSHTAR,

        /// <remarks/>
        IZEH,

        /// <remarks/>
        RAMHORMOZ,

        /// <remarks/>
        ANDIMESHK,

        /// <remarks/>
        SHADEGAN,

        /// <remarks/>
        BANDAR_MAHSHAHR,

        /// <remarks/>
        BAGHMALEK,

        /// <remarks/>
        HOVEYZEH,

        /// <remarks/>
        HAFTKEL,

        /// <remarks/>
        BEHBAHAN,

        /// <remarks/>
        AGHAJARI,

        /// <remarks/>
        MANTAGHE_AZAD_ARVAND,

        /// <remarks/>
        SOLTANIYEH,

        /// <remarks/>
        ZARRINABAD,

        /// <remarks/>
        KHORRAMDARREH,

        /// <remarks/>
        AB_BAR,

        /// <remarks/>
        MAHNESHAN,

        /// <remarks/>
        ZANJAN,

        /// <remarks/>
        ABHAR,

        /// <remarks/>
        QEYDAR,

        /// <remarks/>
        TAROM,

        /// <remarks/>
        EAJROOD,

        /// <remarks/>
        KHODABANDEH,

        /// <remarks/>
        SEMNAN,

        /// <remarks/>
        GARMSAR,

        /// <remarks/>
        DAMGHAN,

        /// <remarks/>
        SHAHRUD,

        /// <remarks/>
        MAHDISHAHR,

        /// <remarks/>
        ARADAN,

        /// <remarks/>
        MIAMI,

        /// <remarks/>
        HIRMAND,

        /// <remarks/>
        DALGAN,

        /// <remarks/>
        MEHRESTAN,

        /// <remarks/>
        SIB_SURAN,

        /// <remarks/>
        MANTAGHE_AZAD_CHABAHAR,

        /// <remarks/>
        ZAHEDAN,

        /// <remarks/>
        IRANSHAHR,

        /// <remarks/>
        ZABOL,

        /// <remarks/>
        CHABAHAR,

        /// <remarks/>
        SARAVAN,

        /// <remarks/>
        KHASH,

        /// <remarks/>
        NIKSHAHR,

        /// <remarks/>
        GALMURTI,

        /// <remarks/>
        KONARAK,

        /// <remarks/>
        DUSTMOHAMMAD,

        /// <remarks/>
        ZEHAK,

        /// <remarks/>
        SURAN,

        /// <remarks/>
        ZABOLI,

        /// <remarks/>
        SARBAZ_RASAK,

        /// <remarks/>
        FANUJ,

        /// <remarks/>
        QASRQAND,

        /// <remarks/>
        MIRJAVEH,

        /// <remarks/>
        NIMROOZ,

        /// <remarks/>
        HAMOON_MOHAMMADABAD,

        /// <remarks/>
        SEPIDAN,

        /// <remarks/>
        KAVAR,

        /// <remarks/>
        GERASH,

        /// <remarks/>
        SAFA_SHAHR,

        /// <remarks/>
        LAMERD,

        /// <remarks/>
        ARDAKAN,

        /// <remarks/>
        SHIRAZ,

        /// <remarks/>
        EGHLID,

        /// <remarks/>
        DARAB,

        /// <remarks/>
        MARVDASHT,

        /// <remarks/>
        ZARQAN,

        /// <remarks/>
        MAMASANI_NOORABAD,

        /// <remarks/>
        LARESTAN_LAR,

        /// <remarks/>
        FIRUZABAD,

        /// <remarks/>
        NEYRIZ,

        /// <remarks/>
        ESTAHBAN,

        /// <remarks/>
        KHORAMBID,

        /// <remarks/>
        ROSTAM,

        /// <remarks/>
        ZARINDASHT,

        /// <remarks/>
        PASARGAD,

        /// <remarks/>
        FASA,

        /// <remarks/>
        KHARAMEH,

        /// <remarks/>
        KAZERUN,

        /// <remarks/>
        JAHROM,

        /// <remarks/>
        MOHR,

        /// <remarks/>
        SAADATSHAHR,

        /// <remarks/>
        ABADEH,

        /// <remarks/>
        ARSANJAN,

        /// <remarks/>
        BAVANAT,

        /// <remarks/>
        FARS_HAJJIABAD,

        /// <remarks/>
        SARVESTAN,

        /// <remarks/>
        FARASHBAND,

        /// <remarks/>
        KHONJ,

        /// <remarks/>
        QIR,

        /// <remarks/>
        ASHKANAN,

        /// <remarks/>
        MASIRI,

        /// <remarks/>
        GHAZVIN,

        /// <remarks/>
        ABYEK,

        /// <remarks/>
        ALBORZ_ALVAND,

        /// <remarks/>
        BUIN_ZAHRA,

        /// <remarks/>
        AVAJ,

        /// <remarks/>
        TAKESTAN,

        /// <remarks/>
        QOM,

        /// <remarks/>
        QANAVAT,

        /// <remarks/>
        SALAFJEGAN,

        /// <remarks/>
        JAFARIYEH,

        /// <remarks/>
        DASTJERD,

        /// <remarks/>
        KAHAK,

        /// <remarks/>
        DIVANDARREH,

        /// <remarks/>
        SARV_ABAD,

        /// <remarks/>
        DEHGOLAN,

        /// <remarks/>
        KAMYARAN,

        /// <remarks/>
        SAQQEZ,

        /// <remarks/>
        BIJAR,

        /// <remarks/>
        QORVEH,

        /// <remarks/>
        BANEH,

        /// <remarks/>
        MARIVAN,

        /// <remarks/>
        SANANDAJ,

        /// <remarks/>
        ANAR,

        /// <remarks/>
        RAFSANJAN,

        /// <remarks/>
        RIGAN,

        /// <remarks/>
        KERMAN,

        /// <remarks/>
        JIROFT,

        /// <remarks/>
        SIRJAN,

        /// <remarks/>
        BAFT,

        /// <remarks/>
        BAM,

        /// <remarks/>
        BARDSIR,

        /// <remarks/>
        ZARAND,

        /// <remarks/>
        SHAHR_BABAK,

        /// <remarks/>
        KAHNUJ,

        /// <remarks/>
        MOHAMMAD_ABAD,

        /// <remarks/>
        RAVAR,

        /// <remarks/>
        KUHBANAN,

        /// <remarks/>
        ANBAR_ABAD,

        /// <remarks/>
        KERMAN_RUDBAR,

        /// <remarks/>
        QALEH_GANJ,

        /// <remarks/>
        MANUJAN,

        /// <remarks/>
        ARZUIYEH,

        /// <remarks/>
        RABOR,

        /// <remarks/>
        FAHRAJ,

        /// <remarks/>
        NARMASHIR,

        /// <remarks/>
        FARYAB,

        /// <remarks/>
        DALAHOO,

        /// <remarks/>
        SALAS_BABAJANI,

        /// <remarks/>
        HARSIN,

        /// <remarks/>
        SAHNEH,

        /// <remarks/>
        RAVANSAR,

        /// <remarks/>
        ESLAM_ABAD_GHARB,

        /// <remarks/>
        TAZEHABAD,

        /// <remarks/>
        KEREND_GHARB,

        /// <remarks/>
        GHASR_SHIRIN,

        /// <remarks/>
        PAVEH,

        /// <remarks/>
        KANGAVAR,

        /// <remarks/>
        SARPOLEZAHAB,

        /// <remarks/>
        GILANGHARB,

        /// <remarks/>
        JAVANRUD,

        /// <remarks/>
        KERMANSHAH,

        /// <remarks/>
        SONQOR,

        /// <remarks/>
        KOHGILUYEH_DEHDASHT,

        /// <remarks/>
        BOYERAHMAD_YASUJ,

        /// <remarks/>
        GACHSARAN_DOGONBADAN,

        /// <remarks/>
        SISAKHT,

        /// <remarks/>
        LIKAK,

        /// <remarks/>
        CHORAM,

        /// <remarks/>
        LANDEH,

        /// <remarks/>
        BASHT,

        /// <remarks/>
        DENA,

        /// <remarks/>
        BAHMAI,

        /// <remarks/>
        BANDAR_TORKAMAN,

        /// <remarks/>
        ALIABAD_KATUL,

        /// <remarks/>
        KORDKUY,

        /// <remarks/>
        GORGAN,

        /// <remarks/>
        AZADSHAHR,

        /// <remarks/>
        AQQALA,

        /// <remarks/>
        BANDARGAZ,

        /// <remarks/>
        RAMIAN,

        /// <remarks/>
        KALALEH,

        /// <remarks/>
        MARAVEH_TAPPEH,

        /// <remarks/>
        GOMISH_TAPPEH,

        /// <remarks/>
        GONBAD_KAVUS,

        /// <remarks/>
        MINODASHT,

        /// <remarks/>
        GALIKESH,

        /// <remarks/>
        GOMISHAN,

        /// <remarks/>
        DODANGEH,

        /// <remarks/>
        BANDAR_ANZALI,

        /// <remarks/>
        MANTAGHE_AZAD_ANZALI,

        /// <remarks/>
        LANGARUD,

        /// <remarks/>
        RUDSAR,

        /// <remarks/>
        LAHIJAN,

        /// <remarks/>
        RASHT,

        /// <remarks/>
        AMLASH,

        /// <remarks/>
        ASTARA,

        /// <remarks/>
        GILAN_RUDBAR,

        /// <remarks/>
        FUMAN,

        /// <remarks/>
        TAVALESH_HASHTPAR,

        /// <remarks/>
        REZVANSHAHR,

        /// <remarks/>
        SOWMEARAH,

        /// <remarks/>
        ASTANEH_ASHRAFIEH,

        /// <remarks/>
        SIAHKAL,

        /// <remarks/>
        SHAFT,

        /// <remarks/>
        MASAL,

        /// <remarks/>
        KUCHESFAHAN,

        /// <remarks/>
        KHORAMABAD,

        /// <remarks/>
        ALIGHOUDARZ,

        /// <remarks/>
        KOOHDASHT,

        /// <remarks/>
        DOROUD,

        /// <remarks/>
        DELFAN_NOORABAD,

        /// <remarks/>
        AZNA,

        /// <remarks/>
        SELSELEH_ALESHTAR,

        /// <remarks/>
        POLDOKHTAR,

        /// <remarks/>
        SARAB_DOREH,

        /// <remarks/>
        RUMESHKHAN_CHAQABOL,

        /// <remarks/>
        BORUJERD,

        /// <remarks/>
        DOREH,

        /// <remarks/>
        BEHSHAHR,

        /// <remarks/>
        TONEKABON,

        /// <remarks/>
        RAMSAR,

        /// <remarks/>
        SAVADKOOH_POLSEFID,

        /// <remarks/>
        ABBASABAD,

        /// <remarks/>
        BABOL,

        /// <remarks/>
        BABOLSAR,

        /// <remarks/>
        FEREYDUNKENAR,

        /// <remarks/>
        GALUGAH,

        /// <remarks/>
        JUYBAR,

        /// <remarks/>
        CHALUS,

        /// <remarks/>
        SAVADKOOHSHOMALI_SHIRGAH,

        /// <remarks/>
        SIMORGH_KIAKOLA,

        /// <remarks/>
        NEKA,

        /// <remarks/>
        QAEM_SHAHR,

        /// <remarks/>
        MAHMUDABAD,

        /// <remarks/>
        SAVADKOOH,

        /// <remarks/>
        KELARDASHT,

        /// <remarks/>
        AMOL,

        /// <remarks/>
        SARI,

        /// <remarks/>
        NOWSHAHR,

        /// <remarks/>
        NOOR,

        /// <remarks/>
        MIYANDOROUD_SURAK,

        /// <remarks/>
        FARMAHIN,

        /// <remarks/>
        KOMIJAN,

        /// <remarks/>
        MAMUNIYEH,

        /// <remarks/>
        SAVEH,

        /// <remarks/>
        ARAK,

        /// <remarks/>
        MAHALAT,

        /// <remarks/>
        TAFRESH,

        /// <remarks/>
        KHOMEIN,

        /// <remarks/>
        ASHTIAN,

        /// <remarks/>
        SHAZAND_DARBAND,

        /// <remarks/>
        DELIJAN,

        /// <remarks/>
        KHONDAB,

        /// <remarks/>
        FARAHAN,

        /// <remarks/>
        ZARANDIEH,

        /// <remarks/>
        BASHAGARD,

        /// <remarks/>
        MANTEGHE_AZAD_KISH,

        /// <remarks/>
        MANTEGHE_AZAD_QESHM,

        /// <remarks/>
        KISH,

        /// <remarks/>
        BANDAR_ABAS,

        /// <remarks/>
        BANDAR_LENGEH,

        /// <remarks/>
        MINAB,

        /// <remarks/>
        QESHM,

        /// <remarks/>
        ABUMUSA,

        /// <remarks/>
        RUDAN_DAHBAREZ,

        /// <remarks/>
        BANDAR_JASK,

        /// <remarks/>
        HORMOZGAN_HAJJIABAD,

        /// <remarks/>
        KHAMIR,

        /// <remarks/>
        BASTAK,

        /// <remarks/>
        PARSIAN,

        /// <remarks/>
        HORMOZGAN_SARDASHT,

        /// <remarks/>
        SIRIK,

        /// <remarks/>
        BAHAR_LALEJIN,

        /// <remarks/>
        RAZAN_QORVEHDARJAZIN,

        /// <remarks/>
        HAMEDAN,

        /// <remarks/>
        NAHAVAND,

        /// <remarks/>
        KABUDARAHANG,

        /// <remarks/>
        ASAD_ABAD,

        /// <remarks/>
        TUYSERKAN,

        /// <remarks/>
        MALAYER,

        /// <remarks/>
        FAMENIN,
    }

    public enum PointOfServiceLanguage
    {
        /// <remarks/>
        FARSI,

        /// <remarks/>
        ENGLISH,
    }

    public enum CardEntryMode
    {
        /// <remarks/>
        UNKNOWN,

        /// <remarks/>
        MANUALLY_ENTERED,

        /// <remarks/>
        TRACK_READ,
    }

    public enum PINEntryMode
    {
        /// <remarks/>
        UNKNOWN,

        /// <remarks/>
        PIN_ENTERED,

        /// <remarks/>
        PIN_NOT_ENTERED,

        /// <remarks/>
        PIN_AND_SECURITY_DATA_ENTERED,
    }

    public enum PointOfServiceCondition
    {
        /// <remarks/>
        NORMAL,

        /// <remarks/>
        CARDHOLDER_NOT_PRESENT,

        /// <remarks/>
        SUPERVISOR_NOT_PRESENT,

        /// <remarks/>
        CARDHOLDER_PRESENT_CARD_NOT,

        /// <remarks/>
        REQUEST_FROM_NOT_PRESENT_TERMINAL,

        /// <remarks/>
        CARDHOLDER_AUTHORIZED,
    }

    public enum NetworkCommunicationType
    {
        /// <remarks/>
        PRIVATE_NETWORK,

        /// <remarks/>
        OPEN_NETWORK,
    }

    public enum MessageAuthenticationType
    {
        /// <remarks/>
        NOT_USED,

        /// <remarks/>
        SPECIAL_ALGORITHMS_USED,

        /// <remarks/>
        STANDARD_ALGORITHMS_USED,
    }

    public enum CryptographyType
    {
        /// <remarks/>
        NOT_USED,

        /// <remarks/>
        PKI_ALGORITHM_USED,

        /// <remarks/>
        SPECIAL_ALGORITHMS_USED,
    }

    public enum CryptographyMethod
    {

        /// <remarks/>
        NONE,

        /// <remarks/>
        CHANNEL_ENCRYPTION,

        /// <remarks/>
        END_TO_END_ENCRYPTION,

        /// <remarks/>
        CHANNEL_AND_END_TO_END_ENCRYPTION,
    }
    public enum PinEntryMode
    {

        /// <remarks/>
        UNKNOWN,

        /// <remarks/>
        PIN_ENTERED,

        /// <remarks/>
        PIN_NOT_ENTERED,

        /// <remarks/>
        PIN_AND_SECURITY_DATA_ENTERED,
    }


}
