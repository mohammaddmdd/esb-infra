using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class Estelam3TPersonInfoResult
    {
        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("officeName")]
        public string OfficeName { get; set; } // Base64 encoded

        [JsonProperty("bookNo")]
        public string BookNo { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("deathStatus")]
        public List<string> DeathStatus { get; set; }

        [JsonProperty("shenasnameNo")]
        public string ShenasnameNo { get; set; }

        [JsonProperty("officeCode")]
        public string OfficeCode { get; set; }

        [JsonProperty("bookRow")]
        public List<string> BookRow { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("nin")]
        public string Nin { get; set; }

        [JsonProperty("shenasnameSerial")]
        public string ShenasnameSerial { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("shenasnameSeri")]
        public string ShenasnameSeri { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }
    }

    public class Estelam3TPersonInfo
    {
        public string FatherName { get; set; }

        public string OfficeName { get; set; } // Base64 encoded

        public string BookNo { get; set; }

        public string Gender { get; set; }

        public List<string> DeathStatus { get; set; }

        public string ShenasnameNo { get; set; }

        public string OfficeCode { get; set; }

        public List<string> BookRow { get; set; }

        public string BirthDate { get; set; }

        public string Nin { get; set; }

        public string ShenasnameSerial { get; set; }

        public string Name { get; set; }

        public string ShenasnameSeri { get; set; }

        public string Family { get; set; }

        public static Estelam3TPersonInfo Set(Estelam3TPersonInfoResult estelam3)
        {
            if (estelam3 is null)
                return null;
            return new Estelam3TPersonInfo
            {
                FatherName = estelam3.FatherName,
                OfficeCode = estelam3.OfficeCode,
                OfficeName = estelam3.OfficeName,
                BirthDate = estelam3.BirthDate,
                BookNo = estelam3.BookNo,
                BookRow = estelam3.BookRow,
                Nin = estelam3.Nin,
                Name = estelam3.Name,
                ShenasnameNo = estelam3.ShenasnameNo,
                ShenasnameSeri = estelam3.ShenasnameSeri,
                Family = estelam3.Family,
                Gender = estelam3.Gender,
                DeathStatus = estelam3.DeathStatus,
                ShenasnameSerial = estelam3.ShenasnameSerial,
                
            };
        }
    }
}
