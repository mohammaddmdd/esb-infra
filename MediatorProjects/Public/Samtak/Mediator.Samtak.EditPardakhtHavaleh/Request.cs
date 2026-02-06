using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.EditPardakhtHavaleh
{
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
        public Pardakht Pardakht { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<NahveyePardakht> NahveyePardakhtList { get; set; }
        /// <summary>
        /// 
        /// </summary>
    }
}
