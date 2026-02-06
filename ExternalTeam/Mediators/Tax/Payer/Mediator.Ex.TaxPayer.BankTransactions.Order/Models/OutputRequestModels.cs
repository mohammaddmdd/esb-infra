using Mediator.Ex.TaxPayer.BankTransactions.Order.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.TaxPayer.BankTransactions.Order.Models
{
    public class OutputRequest
    {
        #region Properties

        public List<OmurMaliatiData> OmurMaliatiInputData { get; set; }
        public ClaimData TaxRequestClaim { get; set; }
        #endregion

        #region Set
        public static OutputRequest Set(List<ReportResponse> details, BodyData body, int? pageNumber)
        {
            if (details is null)
                return null;

            return new OutputRequest
            {
                OmurMaliatiInputData = details != null && details.Any() ? details.Select(OmurMaliatiData.Set).ToList() : null,
                TaxRequestClaim = ClaimData.Set(body, pageNumber)
            };
        }
        #endregion

        #region SetNotFound
        public static OutputRequest SetNotFound(BodyData body)
        {
            return new OutputRequest
            {
                OmurMaliatiInputData = new List<OmurMaliatiData>
                {OmurMaliatiData.SetNotFound(body)},
                TaxRequestClaim = ClaimData.SetNotFound(body)
            };
        }
        #endregion
    }
}
