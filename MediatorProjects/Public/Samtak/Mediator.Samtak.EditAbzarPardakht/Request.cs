using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.EditAbzarPardakht
{
    public class Request
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        //[Description("کد بانک")]
        public AbzarPardakht AbzarPardakht { get; set; }

    }

    public class AbzarPardakht
    {
        public string AbzarPardakhtTypeCode { get; set; }
        public string BankShobehCode { get; set; }
        public string BedounPardakhtOrSanad { get; set; }
        public string BedounTaahod { get; set; }
        public string HadeaghalAsnad { get; set; }
        public string HavalehGheyreBanki { get; set; }
        public string MablaghArzi { get; set; }
        public List<NahveyePardakhtList> NahveyePardakhtList { get; set; }
        public List<PardakhtList> PardakhtList { get; set; }
        public List<SamtakSwiftKargozarList> SamtakSwiftKargozarList { get; set; }

        public List<SanadList> SanadList { get; set; }
        public string ShenasehParvandeh { get; set; }
        public string ShomarehAbzar { get; set; }
        public string ShomarehSabtSefaresh { get; set; }
        public string TarikhGoshayesh { get; set; }
        public string TarikhSarresid { get; set; }
        public string VaziyatAbzarCode { get; set; }

    }


    public class NahveyePardakhtList
    {
        public string Mablagh { get; set; }
        public string MahalTaminArz { get; set; }
        public string ModatBeMah { get; set; }
        public string PardakhtTypeCode { get; set; }
    }

    public class PardakhtList
    {
        public string ArzCode { get; set; }
        public string BankShobehCode { get; set; }
        public string Mablagh { get; set; }
        public string MablaghMoadelBeArzSabtSefaresh { get; set; }
        public string MahalTaminArz { get; set; }
        public string OnvanPardakhtCode { get; set; }
        public string ShomarehAbzar { get; set; }
        public string ShomarehRadif { get; set; }
        public string ShomarehRadifSanad { get; set; }
        public string ShomarehSanadITRS { get; set; }
        public string TarikhPardakht { get; set; }

    }

    public class SamtakSwiftKargozarList
    { 
        public string KargozarTypeCode { get; set; }
        public string SwiftCode { get; set; }
    }

    public class SanadList
    { 
        public string BankShobehCode { get; set; }
        public string MablaghBazrasi { get; set; }
        public string MablaghFOB { get; set; }
        public string MablaghHaml { get; set; }
        public string MablaghSayer { get; set; }
        public string MablaghTakhfif { get; set; }
        public string MablaghTashilat { get; set; }
        public string MeghdarVaznSum { get; set; }
        public string ShomarehAbzar { get; set; }
        public string ShomarehRadif { get; set; }
        public string TarikhBarnameh { get; set; }
        public string TarikhMoameleh { get; set; }
        public string TarikhSarresidPardakht { get; set; }
        public string VaznKhalesSum { get; set; }
        public string VaznNaKhalesSum { get; set; }
        public string Vosouli { get; set; }
    
    }
}
