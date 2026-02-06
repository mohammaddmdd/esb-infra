
namespace Mediator.Ex.Cbi.PodIbanInquiry.Result.Models
{
    public class ResultAccountOwner
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public static ResultAccountOwner Set(PodResultAccountOwner accountOwner)
        {
            if (accountOwner == null)
                return null;

            return new ResultAccountOwner()
            {
                FirstName = accountOwner.FirstName,
                LastName = accountOwner.LastName
            };
        }
    }
}
