using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Helpers;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models
{
    public class OutputRequestTest
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        public static Dictionary<string, string> Set(InputRequestTest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.CheckNullString(queryString, nameof(SaleID), inputRequest.SaleID);
            CommonHelper.CheckNullString(queryString, nameof(Operator), inputRequest.Operator);

            return queryString;
        }
    }
}
