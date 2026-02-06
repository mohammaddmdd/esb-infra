using Mediator.CbiRest.GetBankShoabList.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using Mediator.CbiRest.GetBankShoabList.Helpers;

namespace Mediator.CbiRest.GetBankShoabList.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<ResultData> ResultData { get; set; }

        public static ResultModel Set(Body body, Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == (int)ResultCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = GetResultData(body, message)
            };
        }

        private static List<ResultData> GetResultData(Body body, Message message)
        {
            var resultData = new List<ResultData>();
            if (message.RsCode == (int)ResultCodeType.SuccessResult)
            {
                resultData.AddRange(body.GetBankShoabListResponse.GetBankShoabListResult.ShoabInfo.Select(shoabInfo => new ResultData
                {
                    ActivityType = shoabInfo.ActivityType.CheckEmptyString(),
                    ActivityTypeName = shoabInfo.ActivityTypeName.CheckEmptyString(),
                    Address = shoabInfo.Address.CheckEmptyString(),
                    CityCD = shoabInfo.CityCD.CheckEmptyString(),
                    CityName = shoabInfo.CityName.CheckEmptyString(),
                    EStateST = shoabInfo.EStateST.CheckEmptyString(),
                    FaxNumber = shoabInfo.FaxNumber.CheckEmptyString(),
                    LastModifyDate = shoabInfo.LastModifyDate.CheckEmptyString(),
                    LicenseDate = shoabInfo.LicenseDate.CheckEmptyString(),
                    LicenseNumber = shoabInfo.LicenseNumber.CheckEmptyString(),
                    OpenDate = shoabInfo.OpenDate.CheckEmptyString(),
                    PhoneNumber = shoabInfo.PhoneNumber.CheckEmptyString(),
                    Region = shoabInfo.Region.CheckEmptyString(),
                    ShobeCode = shoabInfo.ShobeCode.CheckEmptyString(),
                    ShobeEdghamiCode = shoabInfo.ShobeEdghamiCode.CheckEmptyString(),
                    ShobeEdghamiSwiftCode = shoabInfo.ShobeEdghamiSwiftCode.CheckEmptyString(),
                    ShobeName = shoabInfo.ShobeName.CheckEmptyString(),
                    ShobeOldCode = shoabInfo.ShobeOldCode.CheckEmptyString(),
                    ShobeSwiftCode = shoabInfo.ShobeSwiftCode.CheckEmptyString(),
                    StateCD = shoabInfo.StateCD.CheckEmptyString(),
                    StateName = shoabInfo.StateName.CheckEmptyString(),
                    Status = shoabInfo.Status.CheckEmptyString(),
                    StatusDescription = shoabInfo.StatusDescription.CheckEmptyString(),
                    ZipCode = shoabInfo.ZipCode.CheckEmptyString()
                }));
            }
            else
                resultData = null;
            
            return resultData;
        }
    }

    public class ResultData
    {
        public string ActivityType { get; set; }
        public string ActivityTypeName { get; set; }
        public string Address { get; set; }
        public string CityCD { get; set; }
        public string CityName { get; set; }
        public string EStateST { get; set; }
        public string FaxNumber { get; set; }
        public string LastModifyDate { get; set; }
        public string LicenseDate { get; set; }
        public string LicenseNumber { get; set; }
        public string OpenDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Region { get; set; }
        public string ShobeCode { get; set; }
        public string ShobeEdghamiCode { get; set; }
        public string ShobeEdghamiSwiftCode { get; set; }
        public string ShobeName { get; set; }
        public string ShobeOldCode { get; set; }
        public string ShobeSwiftCode { get; set; }
        public string StateCD { get; set; }
        public string StateName { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public string ZipCode { get; set; }
    }
}
