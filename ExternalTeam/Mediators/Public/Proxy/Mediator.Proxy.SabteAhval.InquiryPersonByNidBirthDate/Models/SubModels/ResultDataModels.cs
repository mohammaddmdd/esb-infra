using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models.SubModels
{
    public class ResultData
    {
        public string NationalId { get; set; }
        public long? BirthDate { get; set; }
        public long? BookNo { get; set; }
        public long? BookRow { get; set; }
        public int? Gender { get; set; }
        public long? OfficeCode { get; set; }
        public long? ShenasnameNo { get; set; }
        public int? DeathDate { get; set; }
        public long? DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public string Name { get; set; }
        public string OfficeName { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public string Zipcode { get; set; }
        public string Zipcode_Desc { get; set; }

        public static ResultData Create(ResponseResultData res)
        {
            return new ResultData
            {
                NationalId = res.NationalId,
                ShenasnameSerial = res.ShenasnameSerial,
                ShenasnameSeri = res.ShenasnameSeri,
                ShenasnameNo = res.ShenasnameNo?.ToSafeLong(),
                BirthDate = res.BirthDate?.ToSafeLong(),
                BookNo = res.BookNo?.ToSafeLong(),
                BookRow =  res.BookRow?.LastOrDefault().ToSafeLong(),
                DeathDate = res.DeathDate?.ToSafeInt(),
                DeathStatus = res.DeathStatus?.LastOrDefault().ToSafeLong(),
                Name = res.Name,
                Family = res.Family,
                Gender = res.Gender?.ToSafeInt(),
                FatherName = res.FatherName,
                OfficeCode = res.OfficeCode?.ToSafeLong(),
                OfficeName = res.OfficeName,
                Zipcode = res.Zipcode,
                Zipcode_Desc = res.Zipcode_Desc
            };
        }
    }

    public class TourismResultData
    {
        public long NationalId { get; set; }
        public string BirthDate { get; set; }
        public string BookNo { get; set; }
        public long? BookRow { get; set; }
        public long? DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public string Gender { get; set; }
        public string Name { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public string DeathDate { get; set; }
        public string Zipcode { get; set; }
        public string Zipcode_Desc { get; set; }

        public static TourismResultData Create(ResponseResultData res)
        {
            return new TourismResultData
            {
                NationalId = res.NationalId.ToSafeLong(),
                ShenasnameSerial = res.ShenasnameSerial,
                ShenasnameSeri = res.ShenasnameSeri,
                ShenasnameNo = res.ShenasnameNo,
                BirthDate = res.BirthDate,
                BookNo = res.BookNo,
                BookRow = res.BookRow?.LastOrDefault().ToSafeLong(),
                DeathDate = res.DeathDate,
                DeathStatus = res.DeathStatus?.LastOrDefault().ToSafeLong(),
                Name = res.Name,
                Family = res.Family,
                Gender = res.Gender,
                FatherName = res.FatherName,
                OfficeCode = res.OfficeCode,
                OfficeName = res.OfficeName,
                Zipcode = res.Zipcode,
                Zipcode_Desc = res.Zipcode_Desc
            };
        }
    }
}
