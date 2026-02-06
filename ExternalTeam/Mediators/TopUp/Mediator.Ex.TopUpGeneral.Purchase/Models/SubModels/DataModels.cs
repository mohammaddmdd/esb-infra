namespace Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels
{
    public class EbtekarResultDataModel
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        public static EbtekarResultDataModel Set(EbtekarResponse response)
        {
            if (response is null || response.ResultData is null) return null;

            return new EbtekarResultDataModel
            {
                SaleID = response.ResultData.SaleID,
                Operator = response.ResultData.Operator,
            };
        }
    }

    public class ParsianResultDataModel
    {
        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public static ParsianResultDataModel Set(ParsianTopupSaleResponse response)
        {
            if (response is null ) 
                return null;

            return new ParsianResultDataModel
            {
                TransactionId = response.TransactionId,
                TransactionDate = response.TransactionDate,
            };
        }
    }
}
