using System.Collections.Generic;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Shared;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Helpers;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Results;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models
{
    public class AccountInquiryResponse
    {
        public decimal TotalBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public int AccountStatus { get; set; }
        public List<Person> Persons { get; set; }

        public static AccountInquiryResponse Create(GetAccountInfoResult result, List<Person> personList)
        {
            if (result == null)
                return null;
            return new AccountInquiryResponse
            {

                TotalBalance = result.ResultData.ActualAmount ?? 0,
                AvailableBalance = result.ResultData.AvailableAmount ?? 0,
                AccountStatus = CommonHelper.GetAccountStatus(result?.ResultData?.AccountStatus?.Description),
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
