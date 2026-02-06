using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.SaveAbzarPardakht
{

    public class NahveyePardakht
    {
        /// <summary>
        /// 
        /// </summary>
        public string mablagh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mahalTaminArz { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string modatBeMah { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pardakhtTypeCode { get; set; }
    }

    public class Pardakht
    {
        /// <summary>
        /// 
        /// </summary>
        public string arzCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string bankShobehCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablagh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghMoadelBeArzSabtSefaresh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mahalTaminArz { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string onvanPardakhtCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehAbzar { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehRadif { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehRadifSanad { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehSanadITRS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhPardakht { get; set; }
    }

    public class SamtakSwiftKargozar
    {
        /// <summary>
        /// 
        /// </summary>
        public string kargozarTypeCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string swiftCode { get; set; }
    }

    public class Sanad
    {
        /// <summary>
        /// 
        /// </summary>
        public string bankShobehCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghBazrasi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghFOB { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghHaml { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghSayer { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghTakhfif { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghTashilat { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string meghdarVaznSum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehAbzar { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehRadif { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhBarnameh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhMoameleh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhSarresidPardakht { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string vaznKhalesSum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string vaznNaKhalesSum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string vosouli { get; set; }
    }

    public class AbzarPardakht
    {
        /// <summary>
        /// 
        /// </summary>
        public string abzarPardakhtTypeCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string bankShobehCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string bedounPardakhtOrSanad { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string bedounTaahod { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hadeaghalAsnad { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string havalehGheyreBanki { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghArzi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<NahveyePardakht> nahveyePardakhtList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Pardakht> pardakhtList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<SamtakSwiftKargozar> samtakSwiftKargozarList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Sanad> sanadList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shenasehParvandeh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehAbzar { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehSabtSefaresh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhGoshayesh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhSarresid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string vaziyatAbzarCode { get; set; }
    }

    public class Request
    {
        /// <summary>
        /// 
        /// </summary>
        public AbzarPardakht AbzarPardakht { get; set; }
        /// <summary>
        /// 
        /// </summary>
    }

}
