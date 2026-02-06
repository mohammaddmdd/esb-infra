using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.BlockedContract.Models.SubModels
{
    public class DataResponse
    {
        public string OrganizationPersianName { get; set; }

        public string PersonType { get; set; }

        public string NationalCode { get; set; }

        public string FullName { get; set; }

        public string BlockedDateShamsi { get; set; }
    }
}
