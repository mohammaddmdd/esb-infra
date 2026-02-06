using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                TransactionId = "C5163-E229c9227cff24ebb818c85065933eed5-20220308112731512-3407",
                Account = GetAccount(),
                Customer = GetCustomer()
            };
        }
        private static CustomerTest GetCustomer()
        {
            return new CustomerTest()
            {
                CustomerType = RandomGenerator.StringMaker.GetNumeric(1),
                LegalId = RandomGenerator.StringMaker.GetNumeric(1),
                NationalCd = RandomGenerator.StringMaker.GetNumeric(10),
                Sex = RandomGenerator.StringMaker.GetNumeric(1),
                ShahabCd = RandomGenerator.StringMaker.GetNumeric(16),
                SpecialCases = RandomGenerator.StringMaker.Get()
            };
        }
        private static AccountTest GetAccount()
        {
            return new AccountTest()
            {
                AccountCode = RandomGenerator.StringMaker.GetNumeric(5),
                AccountNature = RandomGenerator.StringMaker.Get(),
                AccountState = RandomGenerator.StringMaker.GetNumeric(1),
                AccountType = RandomGenerator.StringMaker.GetNumeric(2),
                ArzCode = RandomGenerator.StringMaker.GetNumeric(2),
                BankCode = RandomGenerator.StringMaker.GetNumeric(2),
                ChangeDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                DepositType = RandomGenerator.StringMaker.GetNumeric(1),
                FollowCode = RandomGenerator.StringMaker.GetNumeric(3),
                OpenDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                SamatId = RandomGenerator.StringMaker.GetNumeric(5),
                ShebaId = RandomGenerator.StringMaker.GetNumeric(16),
                ShobeCode = RandomGenerator.StringMaker.GetNumeric(3),
                WithdrawalDeviceType = RandomGenerator.StringMaker.GetNumeric(2)
            };
        }
    }
}
