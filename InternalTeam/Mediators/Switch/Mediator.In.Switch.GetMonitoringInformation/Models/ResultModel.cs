using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Switch.GetMonitoringInformation.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List<Data> responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }

    public class Result
    {
        public int Code { get; set; }
        public long? Amount { get; set; }
        public string Dispenser { get; set; }
        public int NoteA { get; set; }
        public int NoteB { get; set; }
        public int NoteC { get; set; }
        public int NoteD { get; set; }
        public string Description { get; set; }
        public string State { get; set; }
        public int Connection { get; set; }
        public string PaperJ { get; set; }
        public string KnifeJ { get; set; }
        public string PrintHeadJ { get; set; }
        public string RibbonJ { get; set; }
        public string TotJournal { get; set; }
        public string PaperP { get; set; }
        public string KnifeP { get; set; }
        public string PrintHeadP { get; set; }
        public string RibbonP { get; set; }
        public string TotPaper { get; set; }
        public string DeviceStaJournal { get; set; }
        public string DeviceStaPaper { get; set; }
        public string ErrorSeverityCassetteA { get; set; }
        public string ErrorSeverityCassetteB { get; set; }
        public string ErrorSeverityCassetteC { get; set; }
        public string ErrorSeverityCassetteD { get; set; }
        public string LocatinA { get; set; }
        public string LocatinB { get; set; }
        public string LocatinC { get; set; }
        public string LocatinD { get; set; }
        public string DeviceStaA { get; set; }
        public string DeviceStaB { get; set; }
        public string DeviceStaC { get; set; }
        public string DeviceStaD { get; set; }
        public static List<Result> Set(List<Data> responseModels)
        {
            return responseModels == null ? null : responseModels.Select(item => new Result
            {
                Code = item.Code,
                Amount = item.Amount,
                Dispenser = item.Dispenser,
                NoteA = item.Notea,
                NoteB = item.Noteb,
                NoteC = item.NoteC,
                NoteD = item.Noted,
                Description = item.Description,
                State = item.State,
                Connection = item.Connection,
                PaperJ = item.Paperj,
                KnifeJ = item.Knifej,
                PrintHeadJ = item.Printheadj,
                RibbonJ = item.Ribbonj,
                TotJournal = item.Tot_journal,
                PaperP = item.Paperp,
                KnifeP = item.Knifep,
                PrintHeadP = item.Printheadp,
                RibbonP = item.Ribbonp,
                TotPaper = item.Tot_paper,
                DeviceStaJournal = item.Device_stajournal,
                DeviceStaPaper = item.Device_stapaper,
                ErrorSeverityCassetteA = item.Error_severitycassettea,
                ErrorSeverityCassetteB = item.Error_severitycassetteb,
                ErrorSeverityCassetteC = item.Error_severitycassettec,
                ErrorSeverityCassetteD = item.Error_severitycassetted,
                LocatinA = item.Locatin_a,
                LocatinB = item.Locatin_b,
                LocatinC = item.Locatin_c,
                LocatinD = item.Locatin_d,
                DeviceStaA = item.Device_sta_a,
                DeviceStaB = item.Device_sta_b,
                DeviceStaC = item.Device_sta_c,
                DeviceStaD = item.Device_sta_d,
            }).ToList();
        }

    }
}
