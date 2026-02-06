using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels
{
    public class ResultDataModel
    {
        public string NationalId { get; set; }
        public string BirthDate { get; set; }
        public string BookNo { get; set; }
        public List<string> BookRow { get; set; }
        public List<string> DeathStatus { get; set; }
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
        public object Exceptions { get; set; }

        public static ResultDataModel Set(Return model , object exception=null)
        {
            if (model is null) return null;

            return new ResultDataModel
            {
                Name = model.Name,
                Family = model.Family,
                Gender = model.Gender,
                BookNo = model.BookNo,
                Zipcode = model.Zipcode,
                BirthDate = model.BirthDate,
                DeathDate = model.DeathDate,
                FatherName = model.FatherName,
                OfficeName = model.OfficeName,
                OfficeCode = model.OfficeCode,
                Zipcode_Desc = model.ZipcodeDesc,
                ShenasnameNo = model.ShenasnameNo,
                ShenasnameSeri = model.ShenasnameSeri,
                BookRow = model.BookRow,
                NationalId = model.NationalId.ToSafeString(),
                DeathStatus = model.DeathStatus,
                ShenasnameSerial =model.ShenasnameSerial.ToSafeString(),
                Exceptions=exception
            };
        }
    }
    
}
