using Mediator.Ex.PodIpg.LoanPlanList.Models;
using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.LoanPlanList.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        public static TheoryData<InputTest> SuccessModel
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

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.IntegerMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                Result = new List<LoanPlanSrv>
                {
                    new LoanPlanSrv
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Script = RandomGenerator.StringMaker.Get(),
                        Contract = new LoanContractSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            CreationDate = RandomGenerator.LongMaker.Get(),
                            Guarantor = RandomGenerator.StringMaker.Get(),
                            PlanList =new List<LoanPlanSrv>
                            {

                            },
                            Grantor = new LoanGrantorSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Business = new BusinessSoftSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    ImageInfo = new ImageInfoSrv
                                    {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        HashCode = RandomGenerator.StringMaker.Get(),
                                        Description = RandomGenerator.StringMaker.Get(),
                                        ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                        ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                        Width = RandomGenerator.IntegerMaker.Get(),
                                        Height = RandomGenerator.IntegerMaker.Get()
                                    },
                                    Image = RandomGenerator.StringMaker.Get(),
                                    NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                    Rate = new RateSrv
                                    {
                                        MyRate = RandomGenerator.IntegerMaker.Get(),
                                        Rate = RandomGenerator.IntegerMaker.Get(),
                                        RateCount = RandomGenerator.IntegerMaker.Get()
                                    },
                                    Sheba = RandomGenerator.StringMaker.Get(),
                                    Phone = RandomGenerator.StringMaker.Get(),
                                    ServiceCallName = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.StringMaker.Get()
                                },
                                SupplyAmountTypeCode = RandomGenerator.StringMaker.Get(),
                                SupplyAmountValue = RandomGenerator.StringMaker.Get(),
                                Enable = true,
                                Guild = new GuildSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Code = RandomGenerator.StringMaker.Get(),
                                    ImageInfo = new ImageInfoSrv
                                    {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        HashCode = RandomGenerator.StringMaker.Get(),
                                        Description = RandomGenerator.StringMaker.Get(),
                                        ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                        ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                        Width = RandomGenerator.IntegerMaker.Get(),
                                        Height = RandomGenerator.IntegerMaker.Get()
                                    },
                                    Selected = true
                                },
                                InterestGuild = new GuildSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Code = RandomGenerator.StringMaker.Get(),
                                    ImageInfo = new ImageInfoSrv
                                    {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        HashCode = RandomGenerator.StringMaker.Get(),
                                        Description = RandomGenerator.StringMaker.Get(),
                                        ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                        ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                        Width = RandomGenerator.IntegerMaker.Get(),
                                        Height = RandomGenerator.IntegerMaker.Get()
                                    },
                                    Selected = true
                                },
                                PenaltyGuild = new GuildSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Code = RandomGenerator.StringMaker.Get(),
                                    ImageInfo = new ImageInfoSrv
                                    {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        HashCode = RandomGenerator.StringMaker.Get(),
                                        Description = RandomGenerator.StringMaker.Get(),
                                        ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                        ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                        Width = RandomGenerator.IntegerMaker.Get(),
                                        Height = RandomGenerator.IntegerMaker.Get()
                                    },
                                    Selected = true
                                },
                            },
                            CommissionRate = RandomGenerator.IntegerMaker.Get(),
                            GuaranteedRate = RandomGenerator.IntegerMaker.Get(),
                            AssuranceCreditUseRate = RandomGenerator.IntegerMaker.Get(),
                            VersionNumber = RandomGenerator.StringMaker.Get(),
                            LastVersion = true,
                            AllBusinessesPermitted = true,
                            AllProductsPermitted = false,
                            AllTerminalPermitted = false,
                            PermittedBusinessList = new List<BusinessSoftSrv>()
                            {
                                new BusinessSoftSrv
                                {
                                Id= RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                ImageInfo = new ImageInfoSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    HashCode = RandomGenerator.StringMaker.Get(),
                                    Description = RandomGenerator.StringMaker.Get(),
                                    ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                    ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                    Width = RandomGenerator.IntegerMaker.Get(),
                                    Height = RandomGenerator.IntegerMaker.Get()
                                },
                                Image = RandomGenerator.StringMaker.Get(),
                                NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                Rate = new RateSrv
                                {
                                    MyRate = RandomGenerator.IntegerMaker.Get(),
                                    Rate = RandomGenerator.IntegerMaker.Get(),
                                    RateCount = RandomGenerator.IntegerMaker.Get()
                                },
                                Sheba = RandomGenerator.StringMaker.Get(),
                                Phone = RandomGenerator.StringMaker.Get(),
                                ServiceCallName = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get()
                                }
                            },
                            PermittedProductList = new List<ProductShortSrv>
                            {
                                new ProductShortSrv
                                {
                                    Id=RandomGenerator.LongMaker.Get(),
                                    Name=RandomGenerator.StringMaker.Get(),
                                    Description=RandomGenerator.StringMaker.Get(),
                                    Price=RandomGenerator.IntegerMaker.Get(),
                                    AttributeValues=new List<AttributeValueSrv>
                                    {
                                        new AttributeValueSrv
                                        {
                                            Code=RandomGenerator.StringMaker.Get(),
                                            Name=RandomGenerator.StringMaker.Get(),
                                            Value=RandomGenerator.StringMaker.Get()
                                        }
                                    },
                                    TemplateCode=RandomGenerator.StringMaker.Get(),
                                    Currency=new CurrencySrv
                                    {
                                            Code=RandomGenerator.StringMaker.Get(),
                                            Name=RandomGenerator.StringMaker.Get()
                                    },
                                    Business=new BusinessSoftSrv
                                    {
                                            Id= RandomGenerator.LongMaker.Get(),
                                            Name = RandomGenerator.StringMaker.Get(),
                                            ImageInfo = new ImageInfoSrv
                                            {
                                                Id = RandomGenerator.LongMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get(),
                                                HashCode = RandomGenerator.StringMaker.Get(),
                                                Description = RandomGenerator.StringMaker.Get(),
                                                ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                Width = RandomGenerator.IntegerMaker.Get(),
                                                Height = RandomGenerator.IntegerMaker.Get()
                                            },
                                            Image = RandomGenerator.StringMaker.Get(),
                                            NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                            Rate = new RateSrv
                                            {
                                                MyRate = RandomGenerator.IntegerMaker.Get(),
                                                Rate = RandomGenerator.IntegerMaker.Get(),
                                                RateCount = RandomGenerator.IntegerMaker.Get()
                                            },
                                            Sheba = RandomGenerator.StringMaker.Get(),
                                            Phone = RandomGenerator.StringMaker.Get(),
                                            ServiceCallName = RandomGenerator.StringMaker.Get(),
                                            SsoId = RandomGenerator.StringMaker.Get()
                                    }
                                }
                            },
                            PermittedContactTypeList = new List<ContactTypeSrv>
                            {
                                new ContactTypeSrv
                                {
                                    Id=RandomGenerator.LongMaker.Get(),
                                    Code=RandomGenerator.StringMaker.Get(),
                                    Name=RandomGenerator.StringMaker.Get(),
                                    OwnerId=RandomGenerator.IntegerMaker.Get(),
                                    CreationDate=RandomGenerator.StringMaker.Get(),
                                    UserId=RandomGenerator.IntegerMaker.Get(),
                                    Access=RandomGenerator.StringMaker.Get(),
                                    Cancelable=true,
                                    Scopes=RandomGenerator.ListMaker.GetString()
                                }
                            },
                            PermittedTerminalList = new List<CmsTerminalSrv>
                            {
                                new CmsTerminalSrv
                                {
                                    Id=RandomGenerator.LongMaker.Get(),
                                    TerminalNumber=RandomGenerator.IntegerMaker.Get(),
                                    CreationDate=RandomGenerator.LongMaker.Get(),
                                    Name=RandomGenerator.StringMaker.Get()
                                }
                            },
                            LoanGrantorCeiling = RandomGenerator.IntegerMaker.Get(),
                            MaxBreathingPeriodType = RandomGenerator.StringMaker.Get(),
                            MaxBreathingPeriodCount = RandomGenerator.IntegerMaker.Get(),
                            EndDate = RandomGenerator.LongMaker.Get(),
                            OwnerUser = new UserSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get(),
                                SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                ProfileImage = RandomGenerator.StringMaker.Get()
                            },
                            InquiryNeededList = RandomGenerator.ListMaker.GetString(),
                            InquiryPriorities = RandomGenerator.ListMaker.GetLong(),
                            AutoPayInstallment = false,
                            SubscriptionVerificationNeeded = true,
                            RotativeCredit = false,
                            CardContractInfoSrv = new LoanCreditCardContractInfoSrv
                            {
                                CardCommissionRate = RandomGenerator.IntegerMaker.Get(),
                                CardSubscriptionAmount = RandomGenerator.IntegerMaker.Get(),
                                CashCardCommission = RandomGenerator.IntegerMaker.Get(),
                                CashCardCommissionPayer = new UserSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.StringMaker.Get(),
                                    SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                    ProfileImage = RandomGenerator.StringMaker.Get()
                                },
                                CashCardGroup = RandomGenerator.StringMaker.Get(),
                                ContractRelatedUser = new UserSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.StringMaker.Get(),
                                    SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                    ProfileImage = RandomGenerator.StringMaker.Get()
                                }
                            },
                            PrepaidRate = RandomGenerator.IntegerMaker.Get(),
                            RegisterInBank = true,
                            RegisterInBankDuration = RandomGenerator.IntegerMaker.Get(),
                            BankDetailInfoSrv = new LoanBankDetailInfoSrv
                            {
                                EconomicalSectionCode = RandomGenerator.StringMaker.Get(),
                                Amount = RandomGenerator.IntegerMaker.Get(),
                                Duration = RandomGenerator.IntegerMaker.Get(),
                                SpecialSanctionNumber = RandomGenerator.StringMaker.Get(),
                                ApprovalReference = RandomGenerator.StringMaker.Get(),
                                SanctionDuration = RandomGenerator.IntegerMaker.Get(),
                                ReasonTypeCode = RandomGenerator.StringMaker.Get(),
                                ResourceCode = RandomGenerator.IntegerMaker.Get(),
                                UseType = RandomGenerator.IntegerMaker.Get(),
                                ConsumptionPlaceCode = RandomGenerator.IntegerMaker.Get(),
                                IsicEconomicalSection = RandomGenerator.StringMaker.Get(),
                                IsicSubEconomicalSection = RandomGenerator.StringMaker.Get(),
                                LoanTypeCode = RandomGenerator.StringMaker.Get(),
                                MinimumTotalGrantAmount = RandomGenerator.IntegerMaker.Get()
                            },
                            PartialInstallmentPayment = true,
                            ExtendInfo = new LoanContractExtendInfoSrv
                            {
                                MaximumExtendingCount = RandomGenerator.IntegerMaker.Get(),
                                MinimumExtendingDuration = RandomGenerator.IntegerMaker.Get(),
                                MaximumExtendingDuration = RandomGenerator.IntegerMaker.Get(),
                                MinimumDueDateIntervalDuration = RandomGenerator.IntegerMaker.Get(),
                                ExtendedCommissionRate = RandomGenerator.IntegerMaker.Get(),
                                ExtendPayItem = RandomGenerator.ListMaker.GetString(),
                                DepositAccountNumber = RandomGenerator.StringMaker.Get()
                            },
                            GrantorSupplyAmount = RandomGenerator.IntegerMaker.Get(),
                            LinkForSendInSms = RandomGenerator.StringMaker.Get(),
                            SubscriptionFeeAccountNumber = RandomGenerator.StringMaker.Get(),
                            CommissionAccountNumber = RandomGenerator.StringMaker.Get(),
                            CommissionPayTime = RandomGenerator.StringMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            UniqueId = RandomGenerator.StringMaker.Get(),
                            Creator = new UserSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get(),
                                SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                ProfileImage = RandomGenerator.StringMaker.Get()
                            },
                            Active = false,
                            ParentContract = new LoanContractSoftSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Guarantor = RandomGenerator.StringMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                Grantor = new LoanGrantorSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Business = new BusinessSoftSrv
                                    {
                                        Id = RandomGenerator.IntegerMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        ImageInfo = new ImageInfoSrv
                                        {
                                            Id = RandomGenerator.LongMaker.Get(),
                                            Name = RandomGenerator.StringMaker.Get(),
                                            HashCode = RandomGenerator.StringMaker.Get(),
                                            Description = RandomGenerator.StringMaker.Get(),
                                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                            Width = RandomGenerator.IntegerMaker.Get(),
                                            Height = RandomGenerator.IntegerMaker.Get()
                                        },
                                        Image = RandomGenerator.StringMaker.Get(),
                                        NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                        Rate = new RateSrv
                                        {
                                            MyRate = RandomGenerator.IntegerMaker.Get(),
                                            Rate = RandomGenerator.IntegerMaker.Get(),
                                            RateCount = RandomGenerator.IntegerMaker.Get()
                                        },
                                        Sheba = RandomGenerator.StringMaker.Get(),
                                        Phone = RandomGenerator.StringMaker.Get(),
                                        ServiceCallName = RandomGenerator.StringMaker.Get(),
                                        SsoId = RandomGenerator.StringMaker.Get()
                                    }
                                },
                                LoanGrantorCeiling = RandomGenerator.IntegerMaker.Get(),
                                CreationDate = RandomGenerator.LongMaker.Get(),
                                EndDate = RandomGenerator.LongMaker.Get(),
                                Active = true,
                                VersionNumber = RandomGenerator.StringMaker.Get(),
                                CommissionRate = RandomGenerator.IntegerMaker.Get()
                            },
                            SubContracts = new List<LoanContractSoftSrv>
                            {
                                new LoanContractSoftSrv
                                {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Guarantor = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Grantor = new LoanGrantorSrv
                                    {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        Business = new BusinessSoftSrv
                                        {
                                            Id = RandomGenerator.IntegerMaker.Get(),
                                            Name = RandomGenerator.StringMaker.Get(),
                                            ImageInfo = new ImageInfoSrv
                                            {
                                                Id = RandomGenerator.LongMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get(),
                                                HashCode = RandomGenerator.StringMaker.Get(),
                                                Description = RandomGenerator.StringMaker.Get(),
                                                ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                Width = RandomGenerator.IntegerMaker.Get(),
                                                Height = RandomGenerator.IntegerMaker.Get()
                                            },
                                            Image = RandomGenerator.StringMaker.Get(),
                                            NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                            Rate = new RateSrv
                                            {
                                                MyRate = RandomGenerator.IntegerMaker.Get(),
                                                Rate = RandomGenerator.IntegerMaker.Get(),
                                                RateCount = RandomGenerator.IntegerMaker.Get()
                                            },
                                            Sheba = RandomGenerator.StringMaker.Get(),
                                            Phone = RandomGenerator.StringMaker.Get(),
                                            ServiceCallName = RandomGenerator.StringMaker.Get(),
                                            SsoId = RandomGenerator.StringMaker.Get()
                                        }
                                    },
                                    LoanGrantorCeiling = RandomGenerator.IntegerMaker.Get(),
                                    CreationDate = RandomGenerator.LongMaker.Get(),
                                    EndDate = RandomGenerator.LongMaker.Get(),
                                    Active = true,
                                    VersionNumber = RandomGenerator.StringMaker.Get(),
                                    CommissionRate = RandomGenerator.IntegerMaker.Get()
                                },
                            },
                            ContractSubscriptionFee = RandomGenerator.IntegerMaker.Get(),
                            MinAcceptableRank = RandomGenerator.IntegerMaker.Get()
                        },
                        CreationDate = RandomGenerator.LongMaker.Get(),
                        Creator = new UserSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get()
                        },
                        Active = false,
                        InterestRate = RandomGenerator.IntegerMaker.Get(),
                        PenaltyScript = RandomGenerator.StringMaker.Get(),
                        CardAccountGroupCode = RandomGenerator.StringMaker.Get(),
                        Default = true,
                        InstallmentCount = RandomGenerator.LongMaker.Get(),
                        PeriodCount = RandomGenerator.LongMaker.Get(),
                        PeriodType = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
    }
}
