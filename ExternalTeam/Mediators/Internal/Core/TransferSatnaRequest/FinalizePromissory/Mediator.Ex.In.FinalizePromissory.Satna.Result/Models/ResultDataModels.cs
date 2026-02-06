using Mediator.Ex.In.FinalizePromissory.Satna.Result.Models.SubModels;

namespace Mediator.Ex.In.FinalizePromissory.Satna.Result.Models
{
    public class ResultData
    {
        public string TransactionCode { get; set; }

        internal static ResultData Set(SatnaResult satnaResult)
        {
            if (satnaResult == null)
                return null;

            return new ResultData()
            {
                TransactionCode = satnaResult.TransactionCode
            };
        }
    }
}
