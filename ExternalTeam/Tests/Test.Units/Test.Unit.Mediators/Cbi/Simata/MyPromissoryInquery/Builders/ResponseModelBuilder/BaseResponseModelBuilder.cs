using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Simata.MyPromissoryInquery.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }
        public static Response ValidModelWithoutInfoList { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessfulModel();
            ValidModelWithoutInfoList = BuildSuccessfulModelWithoutInfoList();
        }

        public static TheoryData<InputTest> SuccessfulModel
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

        public static TheoryData<InputTest> SuccessfulModelWithoutInfoList
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModelWithoutInfoList.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessfulModel()
        {
            return new Response()
            {
                ResCode = 1,
                ResMessage = "عملیات با موفقیت انجام شد",
                Info = new List<InfoResponse>
                {
                    new InfoResponse
                    {
                        Role = RandomGenerator.StringMaker.Get(),
                        PromissoryId = RandomGenerator.StringMaker.GetNumeric(20),
                        IssuerType = RandomGenerator.StringMaker.Get(1),
                        IssuerNN = RandomGenerator.StringMaker.GetNumeric(10),
                        IssuerSanaCode = RandomGenerator.StringMaker.GetNumeric(10),
                        IssuerCellphone = RandomGenerator.LongMaker.Get(),
                        IssuerFullName = Faker.Name.FullName(),
                        IssuerAccountNumber = RandomGenerator.StringMaker.GetNumeric(15),
                        IssuerAddress = Faker.Address.StreetAddress(),
                        RecipientType = RandomGenerator.StringMaker.Get(1),
                        RecipientNN = RandomGenerator.StringMaker.GetNumeric(15),
                        RecipientSanaCode = RandomGenerator.StringMaker.GetNumeric(15),
                        RecipientCellphone = RandomGenerator.LongMaker.Get(),
                        RecipientFullName = Faker.Name.FullName(),
                        RecipientAddress = Faker.Address.StreetAddress(),
                        Amount = RandomGenerator.LongMaker.Get(),
                        DueDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd"),
                        Description = RandomGenerator.StringMaker.Get(),
                        PaymentId = RandomGenerator.LongMaker.Get(),
                        CreationDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd"),
                        CreationTime = RandomGenerator.StringMaker.GetTimeNow(),
                        State = RandomGenerator.StringMaker.Get(1),
                        Guarantors = new List<GuarantorResponse>
                        {
                            new GuarantorResponse
                            {
                                GuaranteeType = RandomGenerator.StringMaker.Get(1),
                                GuaranteeNN = RandomGenerator.StringMaker.GetNumeric(15),
                                GuaranteeSanaCode = RandomGenerator.StringMaker.GetNumeric(15),
                                GuaranteeCellphone = RandomGenerator.LongMaker.Get(),
                                GuaranteeFullName = Faker.Name.FullName(),
                                GuaranteeAccountNumber = RandomGenerator.StringMaker.GetNumeric(20),
                                GuaranteeAddress = Faker.Address.StreetAddress(),
                                NationalNumber = RandomGenerator.StringMaker.GetNumeric(10),
                                Description = RandomGenerator.StringMaker.Get(),
                                CreationDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd"),
                                CreationTime = RandomGenerator.StringMaker.GetTimeNow()
                            }
                        },
                        Endorsements = new List<EndorsementResponse>
                        {
                            new EndorsementResponse
                            {
                                IssuerType = RandomGenerator.StringMaker.Get(1),
                                IssuerNN = RandomGenerator.StringMaker.GetNumeric(10),
                                IssuerSanaCode = RandomGenerator.StringMaker.GetNumeric(10),
                                IssuerCellphone = RandomGenerator.LongMaker.Get(),
                                IssuerFullName = Faker.Name.FullName(),
                                IssuerAccountNumber = RandomGenerator.StringMaker.GetNumeric(20),
                                IssuerAddress = Faker.Address.StreetAddress(),
                                RecipientType = RandomGenerator.StringMaker.Get(1),
                                RecipientNN = RandomGenerator.StringMaker.GetNumeric(20),
                                RecipientSanaCode = RandomGenerator.StringMaker.GetNumeric(15),
                                RecipientCellphone = RandomGenerator.LongMaker.Get(),
                                RecipientFullName = Faker.Name.FullName(),
                                RecipientAddress = Faker.Address.StreetAddress(),
                                Description = RandomGenerator.StringMaker.Get(),
                                CreationDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd"),
                                CreationTime = RandomGenerator.StringMaker.GetTimeNow()
                            }
                        },
                    }
                }
            };
        }

        private static Response BuildSuccessfulModelWithoutInfoList()
        {
            return new Response()
            {
                ResCode = 1,
                ResMessage = "عملیات با موفقیت انجام شد",
                Info = new List<InfoResponse>
                {
                    
                }
            };
        }
    }
}

