
namespace Mediator.In.Core.ScoreUsage.Models
{
    internal class ResultData
    {
        public string TransactionCode { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                TransactionCode = data.TransactionCode
            };
        }
    }
}