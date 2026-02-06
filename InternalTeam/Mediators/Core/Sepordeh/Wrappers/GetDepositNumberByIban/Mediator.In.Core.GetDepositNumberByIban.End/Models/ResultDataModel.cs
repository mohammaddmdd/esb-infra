namespace Mediator.In.Core.GetDepositNumberByIban.End.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }

        public static ResultDataModel Create(string depositNumber)
        {
            if (string.IsNullOrEmpty(depositNumber))
            {
                return null;
            }
            return new ResultDataModel
            {
                DepositNumber = depositNumber
            };
        }
    }
}
