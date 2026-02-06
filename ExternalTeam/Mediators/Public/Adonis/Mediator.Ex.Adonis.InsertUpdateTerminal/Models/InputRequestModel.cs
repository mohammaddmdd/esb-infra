using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Adonis.InsertUpdateTerminal.Models
{
    public class InputRequest
    {
        [Description("کدخودپرداز")]
        public string TerminalNumber { get; set; }

        [Description("نام خودپرداز")]
        public string TerminalName { get; set; }

        [Description("شماره سریال خودپرداز")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SerialNumber { get; set; }

        [Description("گروه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TerminalGroup { get; set; }

        [Description("مدل خودپرداز")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TerminalModel { get; set; }

        [Description("شعبه")]
        public string TerminalBranch { get; set; }

        [Description("کد شعبه")]
        public string BranchCode { get; set; }

        [Description("آدرس شعبه")]
        public string BranchAddress { get; set; }

        [Description("آدرس خودپرداز")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AtmAddress { get; set; }

        [Description("فعال")]
        [JsonProperty(Required = Required.Always)]
        public bool IsActive { get; set; }

        [Description("منطقه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Region { get; set; }

        [Description("نام شهر")]
        public string City { get; set; }

        [Description("نام استان")]
        public string State { get; set; }

        [Description("شعبه/باجه")]
        public string StateBranch { get; set; }

        [Description("طول جغرافیایی")]
        [JsonProperty(Required = Required.Always)]
        public decimal Longitude { get; set; }

        [Description("عرض جغرافیایی")]
        [JsonProperty(Required = Required.Always)]
        public decimal Latitude { get; set; }

        [Description("تراکنش در ساعت اداری")]
        public bool? OfficeHours { get; set; }

        [Description("تاریخ نصب اولیه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;DateTime(yyyy-MM-dd HH:mm:ss)=>1207")]
        public string InstallationDate { get; set; }

        [Description("نوع قرارداد")]
        public string ContractType { get; set; }

        [Description("وضعیت پرستاری")]
        public string CareStatus { get; set; }

        [Description("مکان دستگاه")]
        public string DevicePlace { get; set; }

        [Description("تولیدکننده خودپرداز")]
        public string Producer { get; set; }

        [Description("دستگاه اول شعبه است")]
        public bool? BranchFirstATM { get; set; }

        [Description("IP")]
        public string Ip { get; set; }

        [Description("تاریخ  و زمان جابجایی")]
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy-MM-dd HH:mm:ss)=>1207")]
        public string RelocationDateTime { get; set; }

        public void Validate(string body)
        {
            JObject value = JObject.Parse(body);
            value.TryGetValue("IsActive", System.StringComparison.OrdinalIgnoreCase, out var isActive);
            value.TryGetValue("OfficeHours", System.StringComparison.OrdinalIgnoreCase, out var officeHours);
            value.TryGetValue("BranchFirstATM", System.StringComparison.OrdinalIgnoreCase, out var branchFirstATM);

            var errorList = new List<ErrorItem>();

            if (isActive == null || isActive.Type != JTokenType.Boolean)
                errorList.Add(new ErrorItemWithValue { Code = 1194, ParamName = "IsActive", ParamPath = "IsActive", Values = new List<object> { IsActive } });

            if ((OfficeHours != null && officeHours.Type != JTokenType.Boolean) || (OfficeHours == null && officeHours?.Type == JTokenType.String))
                errorList.Add(new ErrorItemWithValue { Code = 1194, ParamName = "OfficeHours", ParamPath = "OfficeHours", Values = new List<object> { OfficeHours } });

            if ((BranchFirstATM != null && branchFirstATM.Type != JTokenType.Boolean) || (BranchFirstATM == null && branchFirstATM?.Type == JTokenType.String))
                errorList.Add(new ErrorItemWithValue { Code = 1194, ParamName = "BranchFirstATM", ParamPath = "BranchFirstATM", Values = new List<object> { BranchFirstATM } });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", 1038, errorList);
        }
    }
}
