using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.SaveSabtSefaresh
{
    public class KalaList
    {
        /// <summary>
        /// 
        /// </summary>
        public string mablaghFOB { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehTarefeh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tedadOrMeghdar { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string vahedCode { get; set; }
    }

    public class SabtSefaresh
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
        public string codeEghtesadiMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string codeMelliMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string faaliatMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gharardadType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gomrokeMaghsad { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hamlBeDafeat { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<KalaList> kalaList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string keshvarZinaf { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mablaghKolProforma { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string malekiatMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string nameForoushandeh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string nameMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string sabtSefareshType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shenasehForoushandeh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shenasehMelliMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehKartBazarganiMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehMobileMotaghazi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehProforma { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shomarehSabtSefaresh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarigheHaml { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhEnghezaProforma { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tarikhProforma { get; set; }
    }

    public class Request
    {
        /// <summary>
        /// 
        /// </summary>
        public SabtSefaresh SabtSefaresh { get; set; }
        /// <summary>
        /// 
        /// </summary>
    }

}
