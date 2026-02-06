using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static EsbResult ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static EsbResult BuildValidModel()
        {
            return new EsbResult()
            {
                IsSuccess = true,
                RsCode = 1,
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = new ResultData()
                {
                    //AccNum = RandomGenerator.StringMaker.Get(),
                    //IsRial = Faker.Boolean.Random(),
                    AccountNum = RandomGenerator.StringMaker.Get(),
                    Iban = RandomGenerator.StringMaker.Get(),
                    AccountType = new AccountType()
                    {
                        Description = RandomGenerator.StringMaker.Get(),
                        Code = RandomGenerator.IntegerMaker.Get(),
                    },
                    CreateDate = RandomGenerator.StringMaker.Get(),
                    AccountStatus = new AccountStatus()
                    {
                        Code = RandomGenerator.IntegerMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                    },
                    LastChangeDate = RandomGenerator.StringMaker.Get(),
                    ActualAmount = RandomGenerator.IntegerMaker.Get(),
                    AvailableAmount = RandomGenerator.IntegerMaker.Get(),
                    BesAmount = RandomGenerator.IntegerMaker.Get(),
                    BedAmount = RandomGenerator.IntegerMaker.Get(),
                    BlockAmount = RandomGenerator.IntegerMaker.Get(),
                    BlockDate = RandomGenerator.StringMaker.Get(),
                    StampCount = RandomGenerator.StringMaker.Get(),
                    SignCount = RandomGenerator.StringMaker.Get(),
                    SignDescription = RandomGenerator.StringMaker.Get(),
                    RightOfWithdrawalType = new RightOfWithdrawalType()
                    {
                        Code = RandomGenerator.IntegerMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                    },
                    TrusteeBranchCode = RandomGenerator.StringMaker.Get(),

                    AccountOwnershipType = new AccountOwnershipType()
                    {
                        Code = RandomGenerator.IntegerMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                    },
                    CreateBranchCode = RandomGenerator.StringMaker.Get(),
                    CustomerPortions = new List<CustomerPortion>
                    {
                        new CustomerPortion()
                        {
                            CustomerNumber = RandomGenerator.StringMaker.Get(),
                            Portion=RandomGenerator.IntegerMaker.Get()
                        }
                    },
                    CustomerList = new List<Customer>()
                    {
                      new Customer()
                    {
                          CustomerType = new CustomerType()
                          {

                          },
                        
                            Address= RandomGenerator.StringMaker.Get(),
                            CustomerId= RandomGenerator.StringMaker.Get(),
                            PostCode= RandomGenerator.StringMaker.Get(),
                            ValidateCustomer= RandomGenerator.StringMaker.Get(),
                            
                            AddressType= RandomGenerator.StringMaker.Get(),
                            ProvinceCode= RandomGenerator.StringMaker.Get(),
                            CityName= RandomGenerator.StringMaker.Get(),
                            EparchyCode= RandomGenerator.StringMaker.Get(),
                            Cid= RandomGenerator.StringMaker.Get(),
                            ApproveDate= RandomGenerator.StringMaker.Get(),
                            ApproveType= RandomGenerator.StringMaker.Get(),
                            CreateBranchCode= RandomGenerator.StringMaker.Get(),
                            CreateDate= RandomGenerator.StringMaker.Get(),
                            CreateTime= RandomGenerator.StringMaker.Get(),
                            
                            CellphoneNumber= RandomGenerator.StringMaker.Get(),
                            CellphoneNo= RandomGenerator.StringMaker.Get(),
                            Shahab= RandomGenerator.StringMaker.Get(),

                            Email= RandomGenerator.StringMaker.Get(),
                            State= RandomGenerator.StringMaker.Get(),
                            UniversalId= RandomGenerator.StringMaker.Get(),
                            BirthCityCode= RandomGenerator.StringMaker.Get(),
                            BirthCityName= RandomGenerator.StringMaker.Get(),
                            BirthDate= RandomGenerator.StringMaker.Get(),
                            DeathStatus= RandomGenerator.StringMaker.Get(),
                            DegreeType= RandomGenerator.StringMaker.Get(),
                            FatherName= RandomGenerator.StringMaker.Get(),
                            FirstName= RandomGenerator.StringMaker.Get(),
                            GenderType= RandomGenerator.StringMaker.Get(),
                            LastName= RandomGenerator.StringMaker.Get(),
                            MarriageType= RandomGenerator.StringMaker.Get(),
                            NationalCode= RandomGenerator.StringMaker.Get(),
                            BirthCertificateSerialNumber= RandomGenerator.StringMaker.Get(),
                            SerialNumber= RandomGenerator.StringMaker.Get(),
                            SeriNumber= RandomGenerator.StringMaker.Get(),
                            IdentificationDocumentIssueDate= RandomGenerator.StringMaker.Get(),
                            IdentificationDocumentExpirationDate= RandomGenerator.StringMaker.Get(),
                            IdentificationDocumentNumber= RandomGenerator.StringMaker.Get(),
                            IdentificationDocumentType= RandomGenerator.StringMaker.Get(),
                            IdentificationNumber= RandomGenerator.StringMaker.Get(),
                            BirthCountry= RandomGenerator.StringMaker.Get(),
                            Nationality= RandomGenerator.StringMaker.Get(),
                            LatinFirstName= RandomGenerator.StringMaker.Get(),
                            LatinLastName= RandomGenerator.StringMaker.Get(),
                        }

                    },
                    //AccountHaveSupportType = new AccountHaveSupportType
                    //{
                    //    Code = RandomGenerator.StringMaker.Get(),
                    //    Description = RandomGenerator.StringMaker.Get(),
                    //    Name = RandomGenerator.StringMaker.Get(),
                    //},
                    //RightOfWithdrawalType = new RightOfWithdrawalType
                    //{
                    //    Code = RandomGenerator.IntegerMaker.Get(),
                    //    Description = RandomGenerator.StringMaker.Get(),
                    //    Name = RandomGenerator.StringMaker.Get(),
                    //},
                    //TrusteeBranchCode = RandomGenerator.StringMaker.Get(),
                    //RsCode = RandomGenerator.StringMaker.Get(),
                    //TransactionCode = RandomGenerator.StringMaker.Get(),
                    //ErrorMessage = RandomGenerator.StringMaker.Get(),
                    //ResponseTimeMillis = RandomGenerator.StringMaker.Get(),
                    //RequestDateTime = RandomGenerator.StringMaker.Get(),
                    //ResponseDateTime = RandomGenerator.StringMaker.Get(),
                    //CustomerPortionVOList = new CustomerPortionVOList()
                    //{
                    //    CustomerPortionVOs = new List<CustomerPortionVO>
                    //{
                    //    new CustomerPortionVO
                    //    {
                    //        CustomerNumber= RandomGenerator.StringMaker.Get(),
                    //        Portion= RandomGenerator.StringMaker.Get(),
                    //    }
                    //},
                    //},
                }
            };
        }
    }
}
