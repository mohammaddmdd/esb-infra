namespace Mediator.Ex.TopUpGeneral.Inquiry.Models.SubModels
{
    #region Ebtekar

    public class EbtekarResultDataModel
    {
        public string TransactionID { get; set; }

        public static EbtekarResultDataModel Create(EbtekarResponse response)
        {
            if (response?.ResultData is null || string.IsNullOrWhiteSpace(response.ResultData.TransactionID))
                return null;

            return new EbtekarResultDataModel
            {
                TransactionID = response.ResultData.TransactionID,
            };
        }
    }

    #endregion

    #region Parsian

    public class ParsianResultDataModel
    {
        public string TransactionId { get; set; }

        public static ParsianResultDataModel Create(ParsianResponse response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.TransactionId))
                return null;

            return new ParsianResultDataModel
            {
                TransactionId = response.TransactionId,
            };
        }
    }

    #endregion
}
