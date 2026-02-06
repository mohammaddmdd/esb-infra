
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Mediator.In.Insurance.IntroductionLetterIssue.Models
{

    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }

        [JsonProperty("request")]
        public Request Request { get; set; }

        [JsonProperty("shomarehMoarefinameh")]
        public string ShomarehMoarefinameh { get; set; }

        [JsonProperty("moarefinamehID")]
        public string MoarefinamehID { get; set; }

        [JsonProperty("noeKhesarat")]
        public string NoeKhesarat { get; set; }

        [JsonProperty("darsadFerashiz")]
        public string DarsadFerashiz { get; set; }
       
        private string validityDate;
        [JsonProperty("tarikhEtebar")]
        public string TarikhEtebar
        {
            get { return validityDate; }
            set { validityDate = string.IsNullOrEmpty(value) ?null: TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }

        [JsonProperty("taahodDarmani")]
        public string TaahodDarmani { get; set; }

        [JsonProperty("naamBimehShodeh")]
        public string NaamBimehShodeh { get; set; }

        [JsonProperty("naamKhanevadegiBimehShodeh")]
        public string NaamKhanevadegiBimehShodeh { get; set; }

        [JsonProperty("jensiat")]
        public string Jensiat { get; set; }

        private string birthDate;
        [JsonProperty("tarikhTavaload")]
        public string TarikhTavaload 
        { 
            get { return birthDate; }
            set { birthDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); } 
        }
        

        [JsonProperty("codeMelli")]
        public string CodeMelli { get; set; }
         
    }

   public class Request
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }
       
        [JsonProperty("validations")]
        public string[] Validations { get; set; }

        [JsonProperty("markazPezeshkiID")]
        public string MarkazPezeshkiID { get; set; }

        [JsonProperty("bimehShodehID")]
        public string BimehShodehID { get; set; }

        [JsonProperty("enferadiGoroohi")]
        public string EnferadiGoroohi { get; set; }

        [JsonProperty("khedmatPezeshkiID")]
        public string KhedmatPezeshkiID { get; set; }
       
        private string hospitalizationDate;

        [JsonProperty("tarikhBastari")]
        public string TarikhBastari
        {
            get { return hospitalizationDate; }
            set { hospitalizationDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }
      
        private string acceptanceDate;
        [JsonProperty("tarikhHazineh")]
        public string TarikhHazineh
        {
            get { return acceptanceDate; }
            set { acceptanceDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }

        [JsonProperty("mablaghTaahod")]
        public string MablaghTaahod { get; set; }

        [JsonProperty("naamPezeshk")]
        public string NaamPezeshk { get; set; }

        [JsonProperty("sharh")]
        public string Sharh { get; set; }

        [JsonProperty("noeTakhasosID")]
        public string NoeTakhasosID { get; set; }

        [JsonProperty("ellatEslahID")]
        public string EllatEslahID { get; set; }

        [JsonProperty("refID")]
        public string RefID { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("karbarWeb")]
        public string KarbarWeb { get; set; }

    }

    public class Validation
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("errMsgKey")]
        public string ErrMsgKey { get; set; }

        [JsonProperty("parameters")]
        public string[] Parameters { get; set; }

        [JsonProperty("warning")]
        public bool Warning { get; set; }
    }

    public class TimeStampConvertor
    {
        public static string UnixTimeStampToDateTime(string unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(long.Parse(unixTimeStamp)).ToLocalTime();
            return dateTime.Date.GetShamsiDateString().AddSlashToDateString() + " " + dateTime.ToString("hh:mm:ss.fff");
        }
    }
}
