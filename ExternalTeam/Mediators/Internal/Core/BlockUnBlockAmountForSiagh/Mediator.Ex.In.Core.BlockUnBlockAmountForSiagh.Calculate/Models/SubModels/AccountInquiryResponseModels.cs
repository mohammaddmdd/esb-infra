using System.Collections.Generic;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Shared;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Helpers;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Models.SubModels
{
    public class AccountInquiryResponse
    {
        public decimal TotalBalance { get; set; }

        public decimal AvailableBalance { get; set; }

        public int AccountStatus { get; set; }

        public List<Person> Persons { get; set; }

        public static AccountInquiryResponse Create(GetAccountInfoLightInputRequest getaccountInfoLightInput, List<Person> personList)
        {
            if (getaccountInfoLightInput == null)
                return null;

            return new AccountInquiryResponse
            {

                TotalBalance = getaccountInfoLightInput.ResultData?.ActualAmount ?? 0,
                AvailableBalance = getaccountInfoLightInput.ResultData?.AvailableAmount ?? 0,
                AccountStatus = CommonHelper.GetAccountStatus(getaccountInfoLightInput.ResultData?.AccountStatus?.Description),
                Persons = personList
            };
        }

        public static AccountInquiryResponse CreateNotRealResponse(string personCode)
        {
            return new AccountInquiryResponse
            {
                TotalBalance = 54676888,
                AvailableBalance = 54676888,
                AccountStatus = (int)AccountStatusType.Active,
                Persons = new List<Person>()
                {
                    new Person
                    {
                        PersonType = 1 ,
                        PersonCode = personCode ,
                        FirstName = "شيوا",
                        LastName = "طالب زاده",
                        OwnerPercent = 30
                    },
                    new Person
                    {
                        PersonType = 1 ,
                        PersonCode = "54676888" ,
                        FirstName = "علی",
                        LastName = "فاطمی",
                        OwnerPercent = 70
                    }
                }

            };
        }
    }
}
