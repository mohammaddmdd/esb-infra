namespace Mediator.Dgt.Esb.Ach.AddContractSettlement.Models
{
    public class ResultData
    {
        public long NewContractId { get; set; }

        public static ResultData Create(long id)
        {
            if (id == 0)
                return null;

            return new ResultData()
            {
               NewContractId = id
            };
        }
    }
}