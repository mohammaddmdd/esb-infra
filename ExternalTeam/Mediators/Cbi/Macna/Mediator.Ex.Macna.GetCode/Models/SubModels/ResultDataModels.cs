namespace Mediator.Ex.Macna.GetCode.Models.SubModels
{
    public class ResultData
    {
        public long? Trace { get; set; }

        public string MacnaCode { get; set; }

        public string CreditDeclarationReference { get; set; }

        public static ResultData Create(SuccessResponse response)
        {
            if (response?.Result is null)
                return null;

            return new ResultData
            {
                Trace = response.Result.Trace,
                CreditDeclarationReference = response.Result.CreditDeclarationReference,
                MacnaCode = response.Result.MacnaCode
            };
        }
    }
}
