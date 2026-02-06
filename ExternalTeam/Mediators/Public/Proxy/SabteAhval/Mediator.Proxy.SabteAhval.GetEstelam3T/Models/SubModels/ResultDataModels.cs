using System.Collections.Generic;
using System.Linq;

namespace Mediator.Proxy.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class ResultData
    {
        public string BirthDate { get; set; }

        public string BookNo { get; set; }

        public List<string> BookRow { get; set; }

        public List<string> DeathStatus { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string Gender { get; set; }

        public string Name { get; set; }

        public string Nin { get; set; }

        public string OfficeCode { get; set; }

        public string OfficeName { get; set; }

        public string ShenasnameNo { get; set; }

        public string ShenasnameSeri { get; set; }

        public string ShenasnameSerial { get; set; }

        public string DeathDate { get; set; }

        public string ResponseTime { get; set; }

        public string ConversationId { get; set; }

        public string Signature { get; set; }

        public object Exception { get; set; }         
    }

    public class EsbResultData
    {
        public string BirthDate { get; set; }

        public string BookNo { get; set; }

        public string BookRow { get; set; }

        public string DeathStatus { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string Gender { get; set; }

        public string Name { get; set; }

        public string NationalId { get; set; }

        public string OfficeCode { get; set; }

        public string OfficeName { get; set; }

        public string ShenasnameNo { get; set; }

        public string ShenasnameSeri { get; set; }

        public string ShenasnameSerial { get; set; }

        public string DeathDate { get; set; }

        public string ResponseTime { get; set; }

        public string ConversationId { get; set; }

        public string Signature { get; set; }

        public static EsbResultData Set(ResultData response)
        {
            if (response is null)
                return null;

            return new EsbResultData
            {
                NationalId = response.Nin,
                Name = response.Name,
                Family = response.Family,
                FatherName = response.FatherName,
                ShenasnameNo = response.ShenasnameNo,
                ShenasnameSeri = response.ShenasnameSeri,
                ShenasnameSerial = response.ShenasnameSerial,
                BirthDate = response.BirthDate,
                Gender = response.Gender,
                OfficeCode = response.OfficeCode,
                OfficeName = response.OfficeName,
                BookNo = response.BookNo,
                BookRow = response.BookRow?.LastOrDefault(),
                DeathStatus = response.DeathStatus?.LastOrDefault(),
                ResponseTime = response.ResponseTime,
                ConversationId = response.ConversationId,
                Signature = response.Signature,
                DeathDate = response.DeathDate,                
            };
        }
    }
}
