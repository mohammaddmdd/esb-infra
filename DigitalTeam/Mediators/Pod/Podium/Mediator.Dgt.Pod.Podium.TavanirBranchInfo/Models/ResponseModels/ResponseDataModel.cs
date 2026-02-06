using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("ispaid")]
        public bool IsPaid { get; set; }//TODO: Just In outPut

        [JsonProperty("bill_identifier")]
        public long BillIdentifier { get; set; }

        [JsonProperty("payment_identifier")]
        public long? PaymentIdentifier { get; set; }

        [JsonProperty("company_code")]
        public long? CompanyCode { get; set; }

        [JsonProperty("company_name")]
        public string CompanyName { get; set; }

        [JsonProperty("phase")]
        public long? Phase { get; set; }//TODO: string in out put

        [JsonProperty("voltage_type")]
        public long? VoltageType { get; set; }//TODO: string in out put

        [JsonProperty("amper")]
        public long? Amper { get; set; }//TODO: string in out put

        [JsonProperty("contract_demand")]
        public decimal? ContractDemand { get; set; }

        [JsonProperty("tariff_type")]
        public long? TariffType { get; set; }//TODO: string in out put

        [JsonProperty("customer_type")]
        public long? CustomerType { get; set; }

        [JsonProperty("customer_name")]
        public string CustomerName { get; set; }

        [JsonProperty("tel_nember")]
        public string TelNumber { get; set; }

        [JsonProperty("mobile_number")]
        public string MobileNumber { get; set; }

        [JsonProperty("service_add")]
        public string ServiceAdd { get; set; }

        [JsonProperty("service_post_code")]
        public string ServicePostCode { get; set; }

        [JsonProperty("location_status")]
        public long? LocationSratus { get; set; }//TODO: In Doc => char , In description => int

        [JsonProperty("serial_number")]
        public string SerialNumber { get; set; }//TODO: IN Doc Date , In response char

        [JsonProperty("payment_dead_line")]
        public DateTime? PaymentDeadLine { get; set; }//TODO: which Date

        [JsonProperty("last_read_date")]
        public DateTime? LastReadDate { get; set; }//TODO: which Date

        [JsonProperty("license_expire_date")]
        public DateTime? LicenseExpireDate { get; set; }//TODO: which Date

        [JsonProperty("subscription_id")]
        public long? SubscriptionId { get; set; } //TODO: not in doc

        [JsonProperty("file_serial_number")]
        public string FileSerialNumber { get; set; }//TODO: not in doc

        [JsonProperty("x_degree")]
        public decimal? XDegree { get; set; }//TODO: not in doc

        [JsonProperty("y_degree")]
        public decimal? YDegree { get; set; }//TODO: Not in doc

    }
}
