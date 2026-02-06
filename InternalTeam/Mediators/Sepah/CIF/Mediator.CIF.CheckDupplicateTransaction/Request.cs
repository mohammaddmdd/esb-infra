using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CIF.CheckDupplicateTransaction
{
    public class Request
    {
        public string SessionId { get; set; }
        public string ConfirmPassword { get; set; }
        public string OrderId { get; set; }
        public accountType? AccountType { get; set; }
        public string SourceAccount { get; set; }
        public string DestinationCard { get; set; }
        public int ActDate { get; set; }
        public int ActTime { get; set; }
        public long Amount { get; set; }
        public string OptionalDescription { get; set; }
        public string SpecialNumber { get; set; }

        public Request(XElement element)
        {
            var xElement = element; //XElement.Parse(element.LastNode.ToString());
            ConfirmPassword = xElement.GetXmlPropValue("arg1");
            OrderId = xElement.GetXmlPropValue("arg2");
            AccountType = Enum.TryParse(xElement.GetXmlPropValue("arg3"), true, out accountType _accountType) ? _accountType : (accountType?)null;
            SourceAccount = xElement.GetXmlPropValue("arg4");
            DestinationCard = xElement.GetXmlPropValue("arg5");
            ActDate = int.TryParse(xElement.GetXmlPropValue("arg6"), out var _actDate) ? _actDate : 0;
            ActTime = int.TryParse(xElement.GetXmlPropValue("arg7"), out var _actTime) ? _actTime : 0;
            Amount = long.TryParse(xElement.GetXmlPropValue("arg8"), out var _amount) ? _amount : 0;
            OptionalDescription = xElement.GetXmlPropValue("arg9");
            SpecialNumber = xElement.GetXmlPropValue("arg10");

        }

        public bool IsValid()
        {
            return
                !string.IsNullOrWhiteSpace(OrderId) &&
                !string.IsNullOrWhiteSpace(ConfirmPassword) &&
                !string.IsNullOrWhiteSpace(SourceAccount) &&
                !string.IsNullOrWhiteSpace(DestinationCard) &&
                ActDate != 0 && ActDate.ToString().Length == 8 &&
                ActTime != 0 && ActTime.ToString().Length <= 6 &&
                Amount != 0 &&
                AccountType != null;
        }

    }


    public enum accountType
    {


        OTHER,


        JARI_TALAEI,


        KOOTAH_MODDAT_ABER_BANK,


        GHARZOLHASANEH_ABER_BANK,


        SAFAR_CART,


        SAFAR_CART_HAMKAR,


        SANDOOGH_MEHR_REZA,


        GHARZOLHASANEH_TALAEI,


        JARI_TALAEI_DOLATI,


        JARI_TALAEI_AFSARAN_AMEL,


        BON_CART_HAMKAR,


        BON_CART_ENERGY_ATOMI,


        BON_CART_IRAN_KHODRO,


        GHARZOLHASANEH_DANESHAMOOZI,


        KOOTAH_MODDAT_SARBAZAN_NIROO_ENTEZAMI,


        BON_CART_KHABARNEGARAN,


        CART_GARDESHGARI_KHAREJI,


        BON_CART_OMIDBAKHSHAN_HAYAT,


        CART_ETEBARI,


        BON_CART_TAAVONI_NEMOONEH_SABZ_SADRA,


        KOOTAH_MODDAT_IRAN_KHODRO,


        CART_HADIEYH,


        CART_HADIEYH_IARN_KHODRO,


        BON_CART_TABLIGHAT_RAVABET_OMOOMI,


        CART_EDALAT,


        BON_CART_EDAREH_KOL_MANABE_TABIEI_GHAZVIN,


        BON_CART_MOHEMMAT_SAZI,


        BON_CART_SHERKAT_KAVIR_TIER,


        JARI_ASHKHAS,


        JARI_DOLATI,


        JARI_NAMAYANDEGI,


        SEPORDEH_KOOTAH_MODDAT,


        GHARZOLHASANEH_AADI,


        GHARZOLHASANEH_DAR_GARDESH,


        GHARZOLHASANEH_JAVANAN,


        GHARZOLHASANEH_VIZHEH,


        GHARZOLHASANEH_MEHRE_REZA,


        HESABE_BANKHA_NAZD_MA,


        HASEB_JARI_RAKED,


        GHARZOLHASANEH_PASANDAZ_HOGHOOGHI,


        JARI_MOASSESAT_ETEBARI,


        GHARZOLHASANEH_VIZHEH_MASRAF_NASHODE,


        HASEB_JARI_ETEBARI,


        BON_KART_AYANDEH_ANDISH_NEGAR,


        BON_KART_SIMAN_ILAM,


        GHARZOLHASANEH_JARI,


        BON_KART_BONYAN_TOSEE_VA_OMRAN_HADI,


        HESAB_TASVIEH,


        BON_KART_ZIARATI_NAJI_SAFAR,


        BON_KART_SAYER,


        JARI_TALAEE_BANKHA,


        JARI_TALAEE_MOASSESAT_ETEBARI_GHEYREBANKI,


        BOLAND_MODDAT,


        BOLAND_MODDAT_SAMAN,


        KOOTAH_MODDAT_VIZHEH,


        KOOTAH_MODDAT_VIZHEH_SAMAN,


        TAMIN_AATIEH,


        MOSTAMERRI_MADAMOLOMR,


        ABER_BANK_TALAEI,


        HAMSAR_KART,


        KHOOSHE_ZARIN,


        KOOTAH_MODDAT_ABER_BANK_SEPID_SEPAH,


        SEPORDEH_KOOTAH_MODDAT_YAS,


        JARI_TADBIR,


        KOOTAH_MODDAT_TADBIR,


        BOLAND_MODDAT_YEK_SALEH,


        SEPORDE_SARMAYEH_BOLAND_MODDAT_4_SALEH,


        RALI_CART_KISH_SEPAH,


        KOOTAH_MODDAT_ABER_BANK_CART_MORABEHEH,


        TOURIST_CART,


        GHARZOLHASANEH_SEPID_SEPAH,


        HESAB_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ,


        KOOTAH_MODDAT_ABER_BANK_ZENDANIAN,


        SEPORDEH_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ,


        SEPORDEH_BOLAND_MODDAT_YEK_SALEH_OMID,


        TASVIEH_CART_KHARID_SEPAH,


        SEPORDE_SARMAYEH_BOLAND_MODDAT_5_SALEH,


        CART_REFAHI_VEZART_OMOOR_KHAREJEH,


        ABER_BANK_TALAEI_SOLDIERS,


        GHARZOLHASANEH_SOLDIERS,


        KOOTAH_MODDAT_SOLDIERS,


        SEPORDE_KOOTAH_MODDAT_OFOGH,


        JARI_BARAN,


        JARI_GHALB_SEFID,


        SEPORDE_SARMAYEH_BOLAND_MODDAT_1_SALEH,


        SEPORDE_SARMAYEH_KOOTAH_MODDAT_3_MAHE,


        SEPORDE_SARMAYEH_KOOTAH_MODDAT_4_MAHE,


        SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE,


        SEPORDE_SARMAYEH_KOOTAH_MODDAT_9_MAHE,


        SEPORDE_SARMAYEH_BOLAND_MODDAT_2_SALEH,


        SEPORDE_SARMAYEH_BOLAND_MODDAT_3_SALEH,


        SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE_2,


        SEPORDE_SARMAYEH_KOOTAH_MODDAT_COMPANY_PARDAKHT_YAR,


        SEPAH_INTERFACE_ACCOUNT,


        SAYER_BANKHA,
    }

}
