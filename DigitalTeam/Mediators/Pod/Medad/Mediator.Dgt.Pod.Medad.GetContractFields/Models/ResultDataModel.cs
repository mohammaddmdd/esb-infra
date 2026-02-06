namespace Mediator.Dgt.Pod.Medad.GetContractFields.Models
{
    public class ResultData
    {
        public object ContractFields { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ContractFields = data.Result
            };
        }
    }
}
