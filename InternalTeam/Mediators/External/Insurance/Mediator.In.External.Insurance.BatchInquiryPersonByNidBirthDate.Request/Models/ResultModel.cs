using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.External.Insurance.BatchInquiryPersonByNidBirthDate.Request.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(Message message, List<InquiryPersonByNidBirthDateResponceModel> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public long BirthDate { get; set; }
        public long BookNo { get; set; }
        public long BookRow { get; set; }
        public int DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public int Gender { get; set; }
        public string Name { get; set; }
        public long OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public long ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public int DeathDate { get; set; }
        public string Zipcode { get; set; }
        public string Zipcode_Desc { get; set; }

        public static List<Result> Set(List<InquiryPersonByNidBirthDateResponceModel> responseModel)
        {
            return responseModel?.Select(item => new Result
            {
                BirthDate = item.ResultData.BirthDate, 
                BookNo = item.ResultData.BookNo,  
                BookRow = item.ResultData.BookRow,
                DeathStatus = item.ResultData.DeathStatus,
                Family = item.ResultData.Family,
                Gender = item.ResultData.Gender,
                Name = item.ResultData.Name,
                OfficeCode = item.ResultData.OfficeCode,
                OfficeName = item.ResultData.OfficeName,
                ShenasnameNo = item.ResultData.ShenasnameNo,
                ShenasnameSeri = item.ResultData.ShenasnameSeri,
                ShenasnameSerial = item.ResultData.ShenasnameSerial,
                DeathDate = item.ResultData.DeathDate,
                Zipcode = item.ResultData.Zipcode,
                Zipcode_Desc = item.ResultData.Zipcode_Desc,
            }).ToList();
        }
    }
}
