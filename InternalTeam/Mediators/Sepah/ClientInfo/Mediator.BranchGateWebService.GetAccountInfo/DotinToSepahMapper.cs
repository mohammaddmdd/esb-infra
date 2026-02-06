using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BranchGateWebService.GetAccountInfo
{
    public static class DotinToSepahMapper
    {
        public static Dictionary<string, int> AccountTypeMapper = new Dictionary<string, int>()
        {
            {"OTHER",0},
            {"JARI_TALAEI", 1},
            {"KOOTAH_MODDAT_ABER_BANK", 2},
            {"GHARZOLHASANEH_ABER_BANK",3},
            {"SAFAR_CART",4},
            {"SAFAR_CART_HAMKAR",5},
            {"SANDOOGH_MEHR_REZA",6},
            {"GHARZOLHASANEH_TALAEI",11},
            {"JARI_TALAEI_DOLATI",12},
            {"JARI_TALAEI_AFSARAN_AMEL",13},
            {"BON_CART_HAMKAR", 14},
            {"BON_CART_ENERGY_ATOMI",15},
            {"BON_CART_IRAN_KHODRO",16},
            {"GHARZOLHASANEH_DANESHAMOOZI", 17},
            {"KOOTAH_MODDAT_SARBAZAN_NIROO_ENTEZAMI",18},
            {"BON_CART_KHABARNEGARAN",19},
            {"CART_GARDESHGARI_KHAREJI",20},
            {"BON_CART_OMIDBAKHSHAN_HAYAT", 21},
            {"CART_ETEBARI",22 },
            {"BON_CART_TAAVONI_NEMOONEH_SABZ_SADRA",23},
            {"KOOTAH_MODDAT_IRAN_KHODRO",24},
            {"CART_HADIEYH",25 },
            {"CART_HADIEYH_IARN_KHODRO",26},
            {"BON_CART_TABLIGHAT_RAVABET_OMOOMI",27},
            {"CART_EDALAT", 28 },
            {"BON_CART_EDAREH_KOL_MANABE_TABIEI_GHAZVIN",29 },
            {"BON_CART_MOHEMMAT_SAZI",30},
            {"BON_CART_SHERKAT_KAVIR_TIER", 31},
            {"JARI_ASHKHAS",32 },
            {"JARI_DOLATI", 33 },
            {"JARI_NAMAYANDEGI",34},
            {"SEPORDEH_KOOTAH_MODDAT",35},
            {"GHARZOLHASANEH_AADI", 36},
            {"GHARZOLHASANEH_DAR_GARDESH",37},
            {"GHARZOLHASANEH_JAVANAN",38},
            {"GHARZOLHASANEH_VIZHEH",39},
            {"GHARZOLHASANEH_MEHRE_REZA",40},
            {"HESABE_BANKHA_NAZD_MA",41},
            {"HASEB_JARI_RAKED",42},
            {"GHARZOLHASANEH_PASANDAZ_HOGHOOGHI",43},
            {"JARI_MOASSESAT_ETEBARI",44},
            {"GHARZOLHASANEH_VIZHEH_MASRAF_NASHODE",45},
            {"HASEB_JARI_ETEBARI",46},
            {"BON_KART_AYANDEH_ANDISH_NEGAR",47},
            {"BON_KART_SIMAN_ILAM", 48},
            {"GHARZOLHASANEH_JARI", 49},
            {"BON_KART_BONYAN_TOSEE_VA_OMRAN_HADI", 50},
            {"HESAB_TASVIEH",51 },
            {"BON_KART_ZIARATI_NAJI_SAFAR", 52},
            {"BON_KART_SAYER",53 },
            {"JARI_TALAEE_BANKHA",54},
            {"JARI_TALAEE_MOASSESAT_ETEBARI_GHEYREBANKI",55 },
            {"BOLAND_MODDAT",56 },
            {"BOLAND_MODDAT_SAMAN", 57},
            {"KOOTAH_MODDAT_VIZHEH",58},
            {"KOOTAH_MODDAT_VIZHEH_SAMAN",59},
            {"TAMIN_AATIEH",60 },
            {"MOSTAMERRI_MADAMOLOMR",61},
            {"ABER_BANK_TALAEI",62},
            {"HAMSAR_KART", 63 },
            {"KHOOSHE_ZARIN",64 },
            {"KOOTAH_MODDAT_ABER_BANK_SEPID_SEPAH", 65},
            {"SEPORDEH_KOOTAH_MODDAT_YAS",66},
            {"JARI_TADBIR", 67 },
            {"KOOTAH_MODDAT_TADBIR",68},
            {"BOLAND_MODDAT_YEK_SALEH", 69},
            {"SEPORDE_SARMAYEH_BOLAND_MODDAT_4_SALEH",70},
            {"RALI_CART_KISH_SEPAH",71},
            {"KOOTAH_MODDAT_ABER_BANK_CART_MORABEHEH",72},
            {"TOURIST_CART",73 },
            {"GHARZOLHASANEH_SEPID_SEPAH",74},
            {"HESAB_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ",75},
            {"KOOTAH_MODDAT_ABER_BANK_ZENDANIAN",76},
            {"SEPORDEH_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ",77 },
            {"SEPORDEH_BOLAND_MODDAT_YEK_SALEH_OMID",78},
            {"TASVIEH_CART_KHARID_SEPAH",79},
            {"SEPORDE_SARMAYEH_BOLAND_MODDAT_5_SALEH",80},
            {"CART_REFAHI_VEZART_OMOOR_KHAREJEH",81},
            {"ABER_BANK_TALAEI_SOLDIERS",83},
            {"GHARZOLHASANEH_SOLDIERS", 84},
            {"KOOTAH_MODDAT_SOLDIERS",85},
            {"SEPORDE_KOOTAH_MODDAT_OFOGH", 86},
            {"JARI_BARAN",87},
            {"JARI_GHALB_SEFID",88},
            {"SEPORDE_SARMAYEH_BOLAND_MODDAT_1_SALEH",89},
            {"SEPORDE_SARMAYEH_KOOTAH_MODDAT_3_MAHE",90},
            {"SEPORDE_SARMAYEH_KOOTAH_MODDAT_4_MAHE",91},
            {"SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE",92},
            {"SEPORDE_SARMAYEH_KOOTAH_MODDAT_9_MAHE",93},
            {"SEPORDE_SARMAYEH_BOLAND_MODDAT_2_SALEH",94},
            {"SEPORDE_SARMAYEH_BOLAND_MODDAT_3_SALEH",95},
            {"SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE_2", 96 },
            {"SEPORDE_SARMAYEH_KOOTAH_MODDAT_COMPANY_PARDAKHT_YAR", 97},
            {"SEPAH_INTERFACE_ACCOUNT", 98},
            {"SAYER_BANKHA",99}
        };

        public static Dictionary<string, int> AccountStatusMapper = new Dictionary<string, int>()
        {
            {"NORMAL",0},
            {"BLOCK",1},
            {"IDLE",8},
            {"DELETED",9}
        };

        public static Dictionary<string, int> AccountOwnerShipTypeMapper = new Dictionary<string, int>()
        {
            {"REAL",1},
            {"LEGAL",2},
            {"REAL_JOINT",3}

        };
        public static Dictionary<string, int> RightOfWithdrawalTypeMapper = new Dictionary<string, int>()
        {
            {"NO_VALUE",0},
            {"SEPERATELEY",1},
            {"COLLECTIVELY",2}
        };
        public static Dictionary<string, int> AccountHaveSupportTypeMapper = new Dictionary<string, int>()
        {
            {"HAVE_NOT_SUPPORT",0},
            {"HAVE_SUPPORT",1}
        };
    }
}
