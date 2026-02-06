using System.Collections.Generic;
using Mediator.Ex.Topup.Ebtekar.SaleStatus.Helpers;

namespace Mediator.Ex.Topup.Ebtekar.SaleStatus.Models
{
    public class OutputRequest
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        public static Dictionary<string, string> Set(InputRequest inputRequest)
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
