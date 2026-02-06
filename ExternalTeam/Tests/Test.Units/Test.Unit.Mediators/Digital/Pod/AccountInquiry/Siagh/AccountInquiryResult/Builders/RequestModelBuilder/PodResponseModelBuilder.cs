using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryOrder.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder
{
    public class PodResponseModelBuilder
    {
        public static InquiryPodDepositResponseTest ValidModel { get; }
        static PodResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> RecordNotFoundDataModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.RecordNotFoundGeneral).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> ShebaInvalidDataModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.Theshebanumberisinvalid).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> RequiredParameterIsNotEnteredDataModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.RequiredParameterIsNotEntered).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> OnePrarameterIsMandatoryDataModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.OnePrarameterIsMandatory).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnknownErrorDataModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.UnknownError).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> InvalidDateFormatModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.InvalidDateFormat).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> IncorrectInputModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.InputInformationIsIncorrect).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> IncorrectCurrencyModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.IncorrectCurrency).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> InvalidTokenModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.InvalidToken).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> PermissionDeniedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.PodPermissionDenied).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnhandledModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.UnhandledException).ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> WrongInputModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },BuildGeneralUnsuccessModel(PodRsCodeTypes.WrongInputParameters).ToJson())
                };

                return theoryData;
            }
        }
        #region PRIVATE METHODS
        private static InquiryPodDepositResponseTest BuildGeneralUnsuccessModel(PodRsCodeTypes podRsCodeType)
        {
            return new InquiryPodDepositResponseTest()
            {
                IsSuccess = false,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = (int)podRsCodeType
            };
        }
        public static InquiryPodDepositResponseTest BuildValidModel()
        {
            return new InquiryPodDepositResponseTest()
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = (int)RsCodeTypes.SuccessResult,
                ResultData = GetResultData()
            };
        }
        public static InquiryPodDepositResponseTest BuildActiveValidModel(int personType)
        {
            return new InquiryPodDepositResponseTest()
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = (int)RsCodeTypes.SuccessResult,
                ResultData = GetActiveResultData(personType)
            };
        }

        private static PodResultDataTest GetResultData()
        {
            return new PodResultDataTest()
            {
                Count = RandomGenerator.IntegerMaker.Get(1, 10),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Result = GetResult()
            };
        }
        private static PodResultDataTest GetActiveResultData(int personType)
        {
            return new PodResultDataTest()
            {
                Count = RandomGenerator.IntegerMaker.Get(1, 10),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Result = GetActiveResult(personType)
            };
        }

        private static PodResultInquiryPodDepositTest GetResult()
        {
            return new PodResultInquiryPodDepositTest()
            {
                AccountState = RandomGenerator.StringMaker.GetNumeric(1),
                Amount = RandomGenerator.DecimalMaker.Get(),
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                CellphoneNumber = Faker.Phone.Number(),
                CurrencyCode = ResultConsts.IRR,
                DepositNumber = RandomGenerator.StringMaker.Get(),
                DepositType = RandomGenerator.IntegerMaker.Get(1, 4),
                FirstName = Faker.Name.First(),
                LastName = Faker.Name.Last(),
                Iban = $"{ResultConsts.IR}{RandomGenerator.StringMaker.GetNumeric(16)}",
                Owners = GetOwners(),
                PasargadCustomerNumber = RandomGenerator.StringMaker.GetNumeric(5),
                PersonCode = RandomGenerator.StringMaker.GetNumeric(10),
                UserId = RandomGenerator.LongMaker.Get(),
                WithdrawableAmount = RandomGenerator.DecimalMaker.Get()
            };
        }
        private static PodResultInquiryPodDepositTest GetActiveResult(int personType)
        {
            var personCode = string.Empty;
            if (personType == 1)
                personCode = RandomGenerator.StringMaker.GetNumeric(10);

            if (personType == 2)
                personCode = RandomGenerator.StringMaker.GetNumeric(11);
            if (personType == 3 || personType == 4)
                personCode = RandomGenerator.StringMaker.GetNumeric(13);

            return new PodResultInquiryPodDepositTest()
            {
                AccountState = RandomGenerator.StringMaker.GetNumeric(1),
                Amount = RandomGenerator.DecimalMaker.Get(),
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                CellphoneNumber = Faker.Phone.Number(),
                CurrencyCode = ResultConsts.IRR,
                DepositNumber = RandomGenerator.StringMaker.Get(),
                DepositType = personType,
                FirstName = Faker.Name.First(),
                LastName = Faker.Name.Last(),
                Iban = $"{ResultConsts.IR}{RandomGenerator.StringMaker.GetNumeric(16)}",
                Owners = GetOwners(personCode, personType),
                PasargadCustomerNumber = RandomGenerator.StringMaker.GetNumeric(5),
                PersonCode = personCode,
                UserId = RandomGenerator.LongMaker.Get(),
                WithdrawableAmount = RandomGenerator.DecimalMaker.Get()
            };
        }

        private static List<PodResultOwnerTest> GetOwners(string personCode, int personType)
        {
            return new List<PodResultOwnerTest>
            {
                new PodResultOwnerTest(){
                    FirstName = Faker.Name.First(),
                    LastName= Faker.Name.Last(),
                    PersonCode=personCode,
                    PersonType=personType,
                    UserId=RandomGenerator.LongMaker.Get(),
                    OwnerPercent = RandomGenerator.LongMaker.Get(),
                    State=ResultConsts.Active
                }
            };
        }

        private static List<PodResultOwnerTest> GetOwners()
        {
            return new List<PodResultOwnerTest>
            {
                new PodResultOwnerTest(){
                    FirstName = Faker.Name.First(),
                    LastName= Faker.Name.Last(),
                    PersonCode=RandomGenerator.StringMaker.GetNumeric(10),
                    PersonType=(int)PersonTypes.RealPerson,
                    UserId=RandomGenerator.LongMaker.Get(),
                    OwnerPercent = RandomGenerator.LongMaker.Get(),
                    State=ResultConsts.Active
                }
            };
        }
        #endregion
    }
}
