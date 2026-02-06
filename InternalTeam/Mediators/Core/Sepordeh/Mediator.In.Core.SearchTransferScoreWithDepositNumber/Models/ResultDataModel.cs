using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchTransferScoreWithDepositNumber.Models
{
    public class ResultDataModel
    {
        public string OverallCount { get; set; }
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(TransferScoreResultServiceVO response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                OverallCount=response.OverallCount,
                Result = response.TransferScoreServiceVOList?.TransferScoreServiceVO?.Select(x => new Result
                {
                    SourceDepositNumber = x.SourceDepositNumber,
                    SourceCustomerName = x?.SourceCustomerName,
                    DestDepositNumber = x?.DestDepositNumber,
                    DestCustomerName = x?.DestCustomerName,
                    Operation = x?.Operation,
                    Date = x?.Date,
                    TransferScore = x?.TransferScore,
                    TotalRate = x?.TotalRate,
                    Rate = x?.Rate,
                    PreferredRate = x?.PreferredRate,
                    Duration = x?.Duration,
                    StandardRate = x?.StandardRate,
                    DepositScore = x?.DepositScore,
                    RemainingDepositScore = x?.RemainingDepositScore,
                    ScoreStorageType = x?.ScoreStorageType,
                    Description = x?.Description,
                    PersonnelCode = x?.PersonnelCode,
                    RequesterPersonnelCode = x?.RequesterPersonnelCode,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string SourceDepositNumber { get; set; }
        public string SourceCustomerName { get; set; }
        public string DestDepositNumber { get; set; }
        public string DestCustomerName { get; set; }
        public string Operation { get; set; }
        public string Date { get; set; }
        public string TransferScore { get; set; }
        public string TotalRate { get; set; }
        public string Rate { get; set; }
        public string PreferredRate { get; set; }
        public string Duration { get; set; }
        public string StandardRate { get; set; }
        public string DepositScore { get; set; }
        public string RemainingDepositScore { get; set; }
        public string ScoreStorageType { get; set; }
        public string Description { get; set; }
        public string PersonnelCode { get; set; }
        public string RequesterPersonnelCode { get; set; }
    }
}
