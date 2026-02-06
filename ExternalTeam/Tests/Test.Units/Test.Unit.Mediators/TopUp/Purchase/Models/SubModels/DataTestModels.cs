namespace Test.Unit.Mediators.TopUp.Purchase.Models.SubModels
{
    public class EbtekarResultDataTestModel
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        internal static EbtekarResultDataTestModel Set(ResponseTest response)
        {
            if (response is null || response.ResultData is null) return null;

            return new EbtekarResultDataTestModel
            {
                SaleID = response.ResultData.SaleID,
                Operator = response.ResultData.Operator,
            };
        }
    }
}
