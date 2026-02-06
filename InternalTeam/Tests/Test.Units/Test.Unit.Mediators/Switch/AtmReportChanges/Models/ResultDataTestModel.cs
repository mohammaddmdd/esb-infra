using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Test.Unit.Mediators.Switch.AtmReportChanges.Models
{
    public class ResultTestDataModel
    {
        public string CareStatus { get; set; }
        public string RelocationDateTime { get; set; }
        public string TerminalNumber { get; set; }
        public string Config { get; set; }
        public string ContractType { get; set; }
        public string TerminalGroupTitle { get; set; }
        public string Description { get; set; }
        public string BankName { get; set; }
        public string RegionTitle { get; set; }
        public string BranchCode { get; set; }
        public bool IsActive { get; set; }
        public string TerminalBranch { get; set; }
        public bool AntiSkimmer { get; set; }
        public string TerminalName { get; set; }
        public bool BranchFirstAtm { get; set; }
        public string Camera { get; set; }
        public string TerminalGroup { get; set; }
        public string SerialNumber { get; set; }
        public string DevicePlace { get; set; }
        public string Ip { get; set; }
        public string InstallationDate { get; set; }
        public bool OfficeHours { get; set; }
        public string ScreenConvertor { get; set; }
        public string Producer { get; set; }
        public string TerminalModel { get; set; }
        public string TerminalAddress { get; set; }
        public string Region { get; set; }
        public string Status { get; set; }
        public string ScreenConvertorString { get; set; }
        public string CashClass { get; set; }
    }
}