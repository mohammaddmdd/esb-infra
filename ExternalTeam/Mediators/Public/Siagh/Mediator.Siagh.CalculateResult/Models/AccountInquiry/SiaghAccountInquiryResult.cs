using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Siagh.CalculateResult.Models.AccountInquiry
{
    public class SiaghAccountInquiryResult
    {
        public decimal TotalBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public int AccountStatus { get; set; }
        public List<Person> Persons { get; set; }

        public static SiaghAccountInquiryResult Set(PodAccountInquiryResponse podResponse)
        {
            if (podResponse == null)
                return null;

            return new SiaghAccountInquiryResult()
            {
                TotalBalance = podResponse.ResultData?.Result?.Amount ?? 0,
                AvailableBalance = podResponse.ResultData?.Result?.WithdrawableAmount ?? 0,
                AccountStatus = podResponse.ResultData?.Result?.AccountState.ToSafeInt() ?? 0,
                Persons = podResponse?.ResultData?.Result?.Owners?.Select(Person.Set).ToList()
            };
        }
    }

    public class Person
    {
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int OwnerPercent { get; set; }

        public static Person Set(Owner owner)
        {
            if (owner == null)
                return null;

            return new Person()
            {
                PersonType = owner.PersonType.GetValueOrDefault(0),
                PersonCode = owner.PersonCode,
                FirstName = owner.FirstName,
                LastName = owner.LastName,
                OwnerPercent = (int)owner.OwnerPercent.GetValueOrDefault(0)
            };
        }
    }
}
