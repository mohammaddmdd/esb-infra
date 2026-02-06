namespace Mediator.Ex.TopUpGeneral.Inquiry.Models
{
    #region Ebtekar

    public class EbtekarOutputRequest
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        public static EbtekarOutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;
            return new EbtekarOutputRequest
            {
                Operator = inputRequest.Ebtekar.Operator,
                SaleID = inputRequest.Ebtekar.SaleID,
            };
        }
    }

    #endregion

    #region Parsian

    public class ParsianOutputRequest
    {
        public long ReferenceId { get; set; }

        public static ParsianOutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest?.TopupParsian is null)
                return null;

            return new ParsianOutputRequest
            {
                ReferenceId = inputRequest.TopupParsian.ReferenceId,
            };
        }
    }

    #endregion
}
