using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Linq;

namespace Mediator.In.Switch.AtmReportChanges.Models
{
    public class ResultData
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
        public string IsActive { get; set; }
        public string TerminalBranch { get; set; }
        public string AntiSkimmer { get; set; }
        public string TerminalName { get; set; }
        public string BranchFirstAtm { get; set; }
        public string Camera { get; set; }
        public string TerminalGroup { get; set; }
        public string SerialNumber { get; set; }
        public string DevicePlace { get; set; }
        public string Ip { get; set; }
        public string InstallationDate { get; set; }
        public string OfficeHours { get; set; }
        public string ScreenConvertor { get; set; }
        public string Producer { get; set; }
        public string TerminalModel { get; set; }
        public string TerminalAddress { get; set; }
        public string Region { get; set; }
        public string Status { get; set; }
        public string ScreenConvertorString { get; set; }
        public string CashClass { get; set; }
    }

    public class ResultDataModel
    {
        public ResultData[] Result { get; set; }

        public static ResultDataModel Create(ResponseModel[] response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.Select(x => new ResultData()
                {
                    CareStatus = x.CareStatus,
                    RelocationDateTime = !string.IsNullOrEmpty(x.RelocationDate) ?
                        DateTime.Parse(x.RelocationDate.ToDateTimeStringWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss")).GetShamsiDateString().AddSlashToDateString()
                        + " " + DateTime.Parse(x.RelocationDate.ToDateTimeStringWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss")).ToString("hh:mm:ss") : null,
                    TerminalNumber = x.Code,
                    Config = x.Configuration,
                    ContractType = x.ContractType,
                    TerminalGroupTitle = x.GroupTitle,
                    Description = x.Description,
                    BankName = x.BankName,
                    RegionTitle = x.RegionTitle,
                    BranchCode = x.OwnerId,
                    IsActive = x.Enabled.ToSafeString(),
                    TerminalBranch = x.OwnerName,
                    CashClass = x.CashClass,
                    AntiSkimmer = x.AntiSkimmer.ToSafeString(),
                    TerminalName = x.AtmName,
                    BranchFirstAtm = x.BranchFirstAtm.ToSafeString(),
                    Camera = x.Camera,
                    TerminalGroup = x.Group,
                    SerialNumber = x.SerialNumber,
                    DevicePlace = x.DevicePlace,
                    Ip = x.Ip,
                    InstallationDate = !string.IsNullOrEmpty(x.InstallationDate) ?
                        DateTime.Parse(x.InstallationDate.ToDateTimeStringWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss")).GetShamsiDateString().AddSlashToDateString()
                        + " " + DateTime.Parse(x.InstallationDate.ToDateTimeStringWithFormat("yyyyMMddHHmmss", "yyyy/MM/dd HH:mm:ss")).ToString("hh:mm:ss") : null,
                    OfficeHours = x.OfficeHours.ToSafeString(),
                    ScreenConvertor = x.ScreenConverter,
                    Producer = x.Producer,
                    TerminalModel = x.AtmModel,
                    TerminalAddress = x.AtmAddress,
                    Region = x.Region,
                    Status = x.Status,
                    ScreenConvertorString = x.ScreenConverterString,
                }).ToArray()
            };
        }

    }
}
