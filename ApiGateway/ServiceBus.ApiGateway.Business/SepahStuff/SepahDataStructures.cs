using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Business.SepahStuff
{
    public static class SepahDataStructures
    {
        public static Dictionary<string, int> CoreToEdghamRsCodeMappings = new Dictionary<string, int>()
        {
            { "DE_01", 1 },
            { "DE_05", 0 },//عدم وجود اطلاعات
            { "DE_06", 2 },//شماره سپرده صحیح نمی باشد
            { "DE_67", 3 },//سپرده قابلیت واریز ندارد
            { "DE_66", 4 },//سپرده قابلیت برداشت ندارد
            { "DE_13", 8 },//وضعیت سپرده صحیح نمی باشد
            { "DE_14", 8 },//وضعیت سپرده صحیح نمی باشد
            { "DE_15", 8 },//وضعیت سپرده صحیح نمی باشد
            { "DE_16", 8 },//وضعیت سپرده صحیح نمی باشد
            { "DE_19", 9 },//عدم کفایت موجودی
            { "DE_28", 10 },//سپرده توسط تراکنش دیگری قفل می باشد
            { "LO_01", 1},//انجام موفق عملیات
            { "LO_517", 17},//شماره قرارداد/ تسهیلات وجود ندارد
            { "LO_1892", 4320},//لغو تسهیلاتی قبلا انجام شده است

        };
        public static Dictionary<string, int> CMSToEdghamRsCodeMappings = new Dictionary<string, int>()
        {
            //{ this.RsCode + "-" + this.InputData }
            
            { "Success-General", 1 },//1-1//انجام موفق عملیات
            { "InvalidInputData-CardPAN",18},//7-2//شماره کارت صحیح نمی‌باشد
            { "InvalidInputData-CardMustBeHot",25},//7-57//کارت مسدود نمی‌باشد

            { "InvalidInputData-CardState",19},//7-30//عملیات برای این نوع کارت مجاز نمی‌باشد
            { "InvalidInputData-PhysicalCard",19},//7-38//وضعیت کارت صحیح نمی باشد.
            { "BusinessException-General",8},//3-1//وضعیت سپرده صحیح نمی باشد.

            { "InvalidInputData-CardAlreadyHot",24},//7-56//قبلا مسدودی کارت اعلام شده است.
            //{ "InvalidInputData-CardState",24},//7-30//it was deleted from document :D
            { "InvalidInputData-ExpirationDate",22},//7-39//تاریخ انقضا کارت گذشته است.

            //{ "InvalidInputData-CardPAN",2},//7-2 //شماره کارت صحیح نمی باشد// it was deleted from document :D
            { "InvalidInputData-ChangeStateCause",0},//7-55//عدم وجود اطلاعات

            
            { "InvalidInputData_CardAccount", 19 },
            { "InvalidInputData_CardType", 20 },

        };

        public static Dictionary<string, string> CoreStatementMappings = new Dictionary<string, string>()
        {
            {"0", "NOTHING" },//	
            {"1", "TASVIEH_PAYANEH_FOROOSH" },//	تسويه پايانه فروش
            {"2", "AGHSAT_KHODRO"   },//	اقساط خودرو
            {"3", "AMNIBOOS"    },//	آمنیبوس
            {"4", "SHETAB"  },//	شتاب
            {"5", "AGAHI_BESTANKAR" },//	آگهي بستانكار
            {"6", "AGAHI_BEDEHKAR"  },//	آگهى بدهكار
            {"7", "AGAHI_PARDAKHT"  },//	آگهى پرداخت
            {"8", "BEDEHKAR_PAYANEH_FOROOSH"    },//	بدهکاران پايانه فروش
            {"9", "BEDEHKARAN"  },//	بدهكاران
            {"10", "BARAVAT" },//	بروات
            {"11", "BARGASHT_SOOD"   },//	برگشت سود
            {"12", "BESTANKARAN_PAYANEH_FOROOSH" },//	بستانكاران پايانه فروش
            {"13", "BE_ADDI" },//	به عادي
            {"14", "BE_MODDATDAR"    },//	به مدت دار
            {"15", "BEIN_VAHEDHA"    },//	بين واحدها
            {"16", "TASVIEH_HESAB"   },//	تسويه حساب
            {"18", "HOGHOOGH"    },//	حقوق
            {"19", "HAVALEJAT"   },//	حوالجات
            {"20", "HAVALEH_AZ_WEB"  },//	حواله از وب
            {"21", "HAVALEH_BE_WEB"  },//	حواله به وب
            {"22", "DARAMAD" },//	درامد
            {"23", "DASTOOR_PARDAKHT"    },//	دستور پرداخت
            {"24", "SOOD_MODDATDAR"  },//	سود مدت دار
            {"25", "SOOD_BOLAND_MODDAT"  },//	سود بلندمدت
            {"26", "SOOD_SAHAM"  },//	سود سهام
            {"27", "FISH_NAGHDI" },//	فيش نقدى
            {"28", "GHABZ_AB"    },//	قبض آب
            {"29", "GHABZ_BARGH" },//	قبض برق
            {"30", "GHABZ_TELEPHONE" },//	قبض تلفن
            {"31", "GHABZ_GAZ"   },//	قبض گاز
            {"32", "KARMOZD" },//	كارمزد
            {"33", "MOTEFARREGHEH"   },//	متفرقه
            {"34", "NAGHL_AZ_GHABL"  },//	نقل ازقبل
            {"35", "HAZINEH" },//	هزينه
            {"36", "VARIZ_GHEST" },//	واريزقسط
            {"37", "VOSOOLI" },//	وصولى
            {"38", "CHEQUE"  },//	چك
            {"39", "CHEQUE_NAMABAR"  },//	چك نمابر
            {"40", "PARDAKHT"    },//	پرداخت
            {"42", "MANDEHGIRI"  },//	کارمزد مانده گيري
            {"43", "KHARID"  },//	خرید
            {"44", "VARIZ"   },//	واريز
            {"45", "ENTEGHAL"    },//	انتقال
            {"46", "SODOOR_YA_TAMDID_CART"   },//	صدور يا تمديد کارت
            {"47", "PARDAKHT_PAYANEH_FOROOSH"    },//	پرداخت پایانه فروش
            {"48", "YARANEH" },//	يارانه
            {"49", "EFTETAH_HESAB"   },//	افتتاح حساب
            {"50", "SOOD"    },//	سود
            {"51", "BESTANKARAN" },//	بستانكاران
            {"52", "EFTETAH_HESAB_AZ_SHOBEH" },//	افتتاح حساب از شعبه
            {"55", "MOJAVVEZ_PARDAKHT"   },//	مجوز پرداخت
            {"57", "KARMOZD_SOORATHESAB" },//	کارمزد صورتحساب
            {"58", "SEPORDEH"    },//	سپرده
            {"65", "VOJOH_SARGARDAN" },//	وجوه سرگردان
            {"66", "GHEIREH" },//	غيره
            {"68", "BARGHASHTI_SHETAB"   },//	برگشتي شتاب
            {"69", "KHARID_PAYANEH_FOROOSH"  },//	خرید پايانه فروش
            {"70", "KHARID_VA_BARDASHT_PAYANEH_FOROOSH"  },//	خرید و برداشت  پايانه فروش
            {"71", "AGHSAT_MOAVVAGH" },//	اقساط معوق
            {"72", "KARMOZD_ENTEGHAL_AS_HESAB_POSHTIBAN" },//	کارمزد انتقال از حساب پشتیبان
            {"73", "GHOBOOZ_AZ_SHOBEH"   },//	قبوض از شعبه
            {"74", "HAZINEH_DARMAN"  },//	هزینه درمان
            {"75", "VARIZ_GOROUHI"   },//	واریز گروهی
            {"76", "SATNA"   },//	ساتنا
            {"77", "PAYA"    },//	پایا
            {"79", "SABT_ASNAD_HESABDARI"    },//	ثبت اسناد حسابداری
            {"80", "HAZINEY_ATM_VA_POS"  },//	هزينه خودپرداز و پايانه فروش
            {"81", "JAYEZEH" },//	جایزه
            {"82", "RAFE_MOGHAYERAT_SOROOSH" },//	رفع مغایرت سروش
            {"83", "GHABZ_POLICE"    },//	قبض پلیس
            {"84", "KHARID_CARD_HADIEH"  },//	خرید کارت هدیه
            {"85", "KARMOZD_SMS_SERVICE" },//	کارمزد خدمات پیامکی
            {"86", "BARGHASHTI_SATNA_PAYA"   },//	برگشتي ساتنا و پايا
            {"87", "GHABZ_TELEPHON_HAMRAH"   },//	قبض تلفن همراه
            {"88", "AVAREZ_SHAHRDARI"    },//	عوارض شهرداری
            {"89", "TASVIYEH_CART_ETEBARI"   },//	تسویه صورتحساب کارت اعتباری
            {"90", "SHARZH_TELEPHONE"    },//	شارژ تلفن
            {"91", "GHOBOOZ_MOTEFARREGHEH"   },//	قبوض متفرقه
            {"92", "PARDAKHT_BEDOON_CART"    },//	پرداخت بدون کارت
            {"93", "VAJHOLELTEZAM"   },//	وجه الالتزام
            {"94", "GHABZ_OMOOR_MALIYATI"    },//	قبض امور مالیاتی
            {"95", "KARMOZD_CARD_ETEBARI"    },//	کارمزد کارت اعتباری
            {"96", "ARZ" },//	ارز
            {"98", "ESLAHIEH"    },//	اصلاحیه
        };


        public static Dictionary<string, string> SepahAccountTypeMappings = new Dictionary<string, string>()
        {
            {"OTHER", "0" },//غیره.	
            {"JARI_TALAEI", "1"},//جاری طلایی.
            {"KOOTAH_MODDAT_ABER_BANK", "2"},//عابر بانک - کوتاه مدت. 
            {"GHARZOLHASANEH_ABER_BANK", "3"},//عابربانک- قرض الحسنه.
            {"SAFAR_CART", "4"},//سفرکارت.
            {"CART_HADIEYH", "25"},//کارت هدیه.
            {"JARI_DOLATI", "33"},//جاری دولتی.
            {"BOLAND_MODDAT", "56"},//بلندمدت.
            {"ABER_BANK_TALAEI", "62"},//جاری بدون دسته چک.
            {"CART_ETEBARI", "22"}//کارت اعتباری.
        };


    }
}

/*
public class ResponseVO implements Serializable {
    public enum RSCodes {
        Success(1),
        LoginFailed(2),
        BusinessException(3),
        SystemException(4),
        SecurityException(5),
        CoreTimeOutException(6),
        InvalidInputData(7),
        CoreResponseException(8),
        CyberCardCountLimited(9),
        CardDoesNotHaveCustomer(10),
        TextOnCardIsNotValid(11),
        OrigTRXHasBeenReversedBefore(12),
        SystemBusy(13),
        UnsupportedService(14),
        DuplicateRefNumber(15),
        RequestHasExpired(16);

  }


   public enum InputData {
    General(1),
    CardPAN(2),
    DateFrom(3),
    DateTo(4),
    Amount(5),
    DepositNumber(6),
    GreatAmount(7),
    CardServiceValueObject_cycleCount(8),
    CardServiceValueObject_type(9),
    CardServiceValueObject_filterList1(10),
    CardServiceValueObject_filterList2(11),
    CardServiceValueObject_currency(12),
    CardServiceValueObject_cycle(13),
    CardServiceValueObject_valueOfOnUs(14),
    CardServiceValueObject_applyTransactionFilter(15),
    CardServiceValueObject_amountOrCount(16),
    CardServiceId(17),
    ThirdPartyOrgId(18),
    CardsCount(19),
    Date(20),
    Time(21),
    TerminalId(22),
    BranchCode(23),
    OrigDate(24),
    OrigTime(25),
    TextOnCard(26),
    InvalidOrigTrx(27),
    CustomerNumber(28),
    PagingParameter(29),
    CardState(30),
    RoutingAccountType(31),
    CardPANAndAmounts(32),
    OrganizationId(33),
    AccountType(34),
    MainAccountNumber(35),
    Pin1(36),
    PublicKey(37),
    PhysicalCard(38),
    ExpirationDate(39),
    PinBlock3(40),
    PinThreeType(41),
    NewCardOwnerName(42),
    CardIsNotCyber(43),
    ReferenceNumber(44),
    FileNumber(45),
    PersonnelCode(46),
    MobileNumber(47),
    OrigRefNumber(48),
    Nin(49),
    WorkingDate(50),
    ServiceConsumer(51),
    FacilityAccountNumber(52);
    CardType(53); 
    CardAccount(54);

  
 */
