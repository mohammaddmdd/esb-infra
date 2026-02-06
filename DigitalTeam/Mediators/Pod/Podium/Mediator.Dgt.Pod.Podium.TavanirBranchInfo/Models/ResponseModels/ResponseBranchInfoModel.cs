using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResponseModels
{
    public class ResponseBranchInfo
    {
        [JsonProperty("bill_identifier")]
        public long? BillIdentifier { get; set; }

        [JsonProperty("ispaid")]
        public bool IsPaid { get; set; }

        [JsonProperty("payment_identifier")]
        public long? PaymentIdentifier { get; set; }

        [JsonProperty("company_code")]
        public long? CompanyCode { get; set; }

        [JsonProperty("company_name")]
        public string CompanyName { get; set; }

        [JsonProperty("Phase")]
        public long? Phase { get; set; }

        [JsonProperty("voltage_type")]
        public long? VoltageType { get; set; }

        [JsonProperty("amper")]
        public long? Amper { get; set; }

        [JsonProperty("contract_demand")]
        public decimal? ContractDemand { get; set; }

        [JsonProperty("tariff_type")]
        public long? TariffType { get; set; }//TODO: string in out put

        [JsonProperty("customer_type")]
        public long? CustomerType { get; set; }

        [JsonProperty("customer_name")]
        public string CustomerName { get; set; }

        [JsonProperty("national_code")]
        public string NationalCode { get; set; }

        [JsonProperty("customer_family")]
        public string CustomerFamily { get; set; }

        [JsonProperty("tel_number")]
        public string TelNumber { get; set; }

        [JsonProperty("mobile_number")]
        public string MobileNumber { get; set; }

        [JsonProperty("service_add")]
        public string ServiceAdd { get; set; }

        [JsonProperty("service_post_code")]
        public string ServicePostCode { get; set; }

        [JsonProperty("location_status")]
        public long? LocationStatus { get; set; }

        [JsonProperty("serial_number")]
        public string SerialNumber { get; set; }

        [JsonProperty("license_expire_date")]
        public DateTime? LicenseExpireDate { get; set; }

        [JsonProperty("subscription_id")]
        public long? SubscriptionId { get; set; }

        [JsonProperty("file_serial_number")]
        public long? FileSerialNumber { get; set; }

        [JsonProperty("x_degree")]
        public decimal? XDegree { get; set; }

        [JsonProperty("y_degree")]
        public decimal? YDegree { get; set; }

        [JsonProperty("pwrCnt")]
        public long? PwrCnt { get; set; }

        [JsonProperty("branchcode")]
        public long? BranchCode { get; set; }

        [JsonProperty("blackout_city")]
        public long? BlackoutCity { get; set; }

        [JsonProperty("lastupdatetime")]
        public DateTime? LastUpdateTime { get; set; }

        [JsonProperty("previous_energy_debit")]
        public long? PreviousEnergyDebit { get; set; }

        [JsonProperty("lat")]
        public decimal? Lat { get; set; }

        [JsonProperty("long")]
        public decimal? Long { get; set; }

        [JsonProperty("City")]
        public string city { get; set; }

        [JsonProperty("answering_phone")]
        public string AnsweringPhone { get; set; }

        [JsonProperty("subscriber_base")]
        public string SubscriberBase { get; set; }

        [JsonProperty("adjustment_factor")]
        public long? AdjustmentFactor { get; set; }

        [JsonProperty("digit_number")]
        public long? DigitNumber { get; set; }

        [JsonProperty("meter_model_fk")]
        public string MeterModelFk { get; set; }

        [JsonProperty("city_fk")]
        public long? CityFk { get; set; }

        [JsonProperty("tariff_fk")]
        public string TariffFk { get; set; }

        [JsonProperty("normal_time")]
        public long? NormalTime { get; set; }

        [JsonProperty("peak_time")]
        public long? PeakTime { get; set; }

        [JsonProperty("low_time")]
        public long? LowTime { get; set; }

        [JsonProperty("prev_reading_date")]
        public DateTime? PrevReadingDate { get; set; } 

        [JsonProperty("reading_date")]
        public DateTime? ReadingDate { get; set; }

        [JsonProperty("gross_amt")]
        public long? GrossAmt { get; set; }

        [JsonProperty("payment_dead_line")]
        public DateTime? PaymentDeadLine { get; set; }

        [JsonProperty("last_read_date")]
        public DateTime? LastReadDate { get; set; }

    }
}
