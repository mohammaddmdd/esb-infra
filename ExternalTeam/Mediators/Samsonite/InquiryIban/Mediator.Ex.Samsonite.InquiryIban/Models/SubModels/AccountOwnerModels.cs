using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samsonite.InquiryIban.Models.SubModels
{
    public class AccountOwnerResult
    {
        public AccountOwnerResult()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public static AccountOwnerResult Create(ResponseData responseData)
        {
            if (responseData is null)
                return null;
            var fullName = responseData.FullName.SplitString(" ").ToList();
            return new AccountOwnerResult
            {
                FirstName = fullName.FirstOrDefault(),
                LastName = fullName.LastOrDefault(),
            };
        }

    }

}
