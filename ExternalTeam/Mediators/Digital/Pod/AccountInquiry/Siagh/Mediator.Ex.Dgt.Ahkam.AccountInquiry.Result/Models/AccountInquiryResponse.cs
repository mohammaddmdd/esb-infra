using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class AccountInquiryResponse
    {
        public decimal? TotalBalance { get; set; }
        public decimal? AvailableBalance { get; set; }
        public int? AccountStatus { get; set; }
        public List<Person> Persons { get; set; }

        public static AccountInquiryResponse Create(PodResultInquiryPodDeposit podResponse, List<Person> personList)
        {
            if (podResponse == null)
                return null;
            return new AccountInquiryResponse
            {

                TotalBalance = podResponse.Amount ?? 0,
                AvailableBalance = podResponse.WithdrawableAmount ?? 0,
                AccountStatus = podResponse.AccountState.ToSafeInt(),
                Persons = personList
            };
        }
        public static AccountInquiryResponse CreateNotRealResponse(string personCode)
        {
            return new AccountInquiryResponse
            {
                TotalBalance = 3155408,
                AvailableBalance = 155173,
                AccountStatus = (int)AccountState.Active,
                Persons = new List<Person>()
                {
                    new Person
                    {
                        PersonType =(int)PersonType.RealPerson,
                        PersonCode = personCode ,
                        FirstName = "نماز",
                        LastName = "احمدين",
                        OwnerPercent = 0
                    }
                }
            };
        }
    }
}
