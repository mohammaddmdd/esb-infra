namespace Mediator.In.Core.CompleteIlcCreditService.Models
{
    internal class ResultData
    {
        public string CreditNumber { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                CreditNumber = data.CompleteIlcCreditVO?.CreditNumber
            };
        }
    }
}