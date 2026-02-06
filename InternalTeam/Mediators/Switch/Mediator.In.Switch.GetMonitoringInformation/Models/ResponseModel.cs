using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Mediator.In.Switch.GetMonitoringInformation.Models
{
    public class ResponseModel
    {
        [JsonProperty(PropertyName = "responseCode")]
        public string ResponseCode { get; set; }
        [JsonProperty(PropertyName = "data")]
        public List<Data> Data { get; set; }
    }

    public class Data
    {
        [JsonProperty(PropertyName = "code")]
        public int Code { get; set; }
        [JsonProperty(PropertyName = "amount")]
        public long? Amount { get; set; }
        [JsonProperty(PropertyName = "dispenser")]
        public string Dispenser { get; set; }
        [JsonProperty(PropertyName = "notea")]
        public int Notea { get; set; }
        [JsonProperty(PropertyName = "noteb")]
        public int Noteb { get; set; }
        [JsonProperty(PropertyName = "notec")]
        public int NoteC { get; set; }
        [JsonProperty(PropertyName = "noted")]
        public int Noted { get; set; }
        [JsonProperty(PropertyName = "description")]
        public string Description { get; set; }
        [JsonProperty(PropertyName = "state")]
        public string State { get; set; }
        [JsonProperty(PropertyName = "connection")]
        public int Connection { get; set; }
        [JsonProperty(PropertyName = "paperj")]
        public string Paperj { get; set; }
        [JsonProperty(PropertyName = "knifej")]
        public string Knifej { get; set; }
        [JsonProperty(PropertyName = "printheadj")]
        public string Printheadj { get; set; }
        [JsonProperty(PropertyName = "ribbonj")]
        public string Ribbonj { get; set; }
        [JsonProperty(PropertyName = "tot_journal")]
        public string Tot_journal { get; set; }
        [JsonProperty(PropertyName = "Paperp")]
        public string Paperp { get; set; }
        [JsonProperty(PropertyName = "knifep")]
        public string Knifep { get; set; }
        [JsonProperty(PropertyName = "printheadp")]
        public string Printheadp { get; set; }
        [JsonProperty(PropertyName = "ribbonp")]
        public string Ribbonp { get; set; }
        [JsonProperty(PropertyName = "tot_paper")]
        public string Tot_paper { get; set; }
        [JsonProperty(PropertyName = "device_stajournal")]
        public string Device_stajournal { get; set; }
        [JsonProperty(PropertyName = "device_stapaper")]
        public string Device_stapaper { get; set; }
        [JsonProperty(PropertyName = "error_severitycassettea")]
        public string Error_severitycassettea { get; set; }
        [JsonProperty(PropertyName = "error_severitycassetteb")]
        public string Error_severitycassetteb { get; set; }
        [JsonProperty(PropertyName = "error_severitycassettec")]
        public string Error_severitycassettec { get; set; }
        [JsonProperty(PropertyName = "error_severitycassetted")]
        public string Error_severitycassetted { get; set; }
        [JsonProperty(PropertyName = "locatin_a")]
        public string Locatin_a { get; set; }
        [JsonProperty(PropertyName = "locatin_b")]
        public string Locatin_b { get; set; }
        [JsonProperty(PropertyName = "locatin_c")]
        public string Locatin_c { get; set; }
        [JsonProperty(PropertyName = "locatin_d")]
        public string Locatin_d { get; set; }
        [JsonProperty(PropertyName = "device_sta_a")]
        public string Device_sta_a { get; set; }
        [JsonProperty(PropertyName = "device_sta_b")]
        public string Device_sta_b { get; set; }
        [JsonProperty(PropertyName = "device_sta_c")]
        public string Device_sta_c { get; set; }
        [JsonProperty(PropertyName = "device_sta_d")]
        public string Device_sta_d { get; set; }
    }
}
