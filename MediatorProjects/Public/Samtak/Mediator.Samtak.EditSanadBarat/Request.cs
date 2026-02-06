using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.EditSanadBarat
{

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

    public class Request
    {
        /// <summary>
        /// 
        /// </summary>
        public Sanad Sanad { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<NahveyePardakht> NahveyePardakhtList { get; set; }
        /// <summary>
        /// 
        /// </summary>
    }

}
