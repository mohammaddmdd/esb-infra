using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models;
using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.Ipg.LoanContractListByInvoice.Builders.ResponseModelBuilder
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
                MessageId = 0,
                ReferenceNumber = "2652084683",
                ErrorCode = 0,
                Message = "عملیات با موفقیت انجام شد",
                Count = 1,
                Ott = "b735b8e8a6dc21c5",
                Result = new List<LoanContractSrv>
                        {
                            new LoanContractSrv()
                            {
                                Id = 0,
                                CreationDate = 0,
                                Guarantor = "string",
                                PlanList = new List<PlanListLoanPlanSrv>
                                    {
                                        new PlanListLoanPlanSrv()
                                            {
                                                Id = 0,
                                                Name = "string",
                                                Script = "string",
                                                CreationDate = 0,
                                                Creator = new LoanPlanCreatorUserSrv() 
                                                        {
                                                            Id = 0,
                                                            Name = "string",
                                                            SsoId = "string",
                                                            SsoIssuerCode = 0,
                                                            ProfileImage = "string"
                                                        },
                                                Active = true,
                                                InterestRate = 0,
                                                PenaltyScript = "string",
                                                CardAccountGroupCode = "string",
                                                Default = true
                                            }
                                    },
                                Grantor = new LoanContractLoanGrantorSrv()  
                                    {
                                        Id = 0,
                                        Business = new LoanGrantorBusinessSoftSrv() 
                                                {
                                                    Id = 0,
                                                    Name = "string",
                                                    ImageInfo = new BusinessImageInfoSrv() 
                                                        {
                                                            Id = 0,
                                                            Name = "string",
                                                            HashCode = "string",
                                                            Description = "string",
                                                            ActualWidth = 0,
                                                            ActualHeight = 0,
                                                            Width = 0,
                                                            Height = 0
                                                        },
                                                    Image = "string",
                                                    NumOfProducts = 0,
                                                    Rate = new RateSrv() 
                                                            {
                                                                MyRate = 0,
                                                                Rate = 0,
                                                                RateCount = 0
                                                            },
                                                    Sheba = "string",
                                                    Phone = "string",
                                                    ServiceCallName = "string",
                                                    SsoId = "string"
                                                },
                                        SupplyAmountTypeCode = "string",
                                        SupplyAmountValue = "string",
                                        Enable = true,
                                        Guild = new Guild() 
                                            {
                                                Id = 0,
                                                Name = "string",
                                                Code = "string",
                                                ImageInfo = new GuildImageInfoSrv() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        HashCode = "string",
                                                        Description = "string",
                                                        ActualWidth = 0,
                                                        ActualHeight = 0,
                                                        Width = 0,
                                                        Height = 0
                                                    },
                                                Selected = true
                                            },
                                        InterestGuild = new InterestGuild() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        Code = "string",
                                                        ImageInfo = new GuildImageInfoSrv() 
                                                                {
                                                                    Id = 0,
                                                                    Name = "string",
                                                                    HashCode = "string",
                                                                    Description = "string",
                                                                    ActualWidth = 0,
                                                                    ActualHeight = 0,
                                                                    Width = 0,
                                                                    Height = 0
                                                                },
                                                        Selected = true
                                                    },
                                        PenaltyGuild = new PenaltyGuild() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        Code = "string",
                                                        ImageInfo = new GuildImageInfoSrv() 
                                                                {
                                                                    Id = 0,
                                                                    Name = "string",
                                                                    HashCode = "string",
                                                                    Description = "string",
                                                                    ActualWidth = 0,
                                                                    ActualHeight = 0,
                                                                    Width = 0,
                                                                    Height = 0
                                                                },
                                                        Selected = true
                                                    }   
                                    },
                                CommissionRate = 0,
                                GuaranteedRate = 0,
                                AssuranceCreditUseRate = 0,
                                VersionNumber = "string",
                                LastVersion = true,
                                AllBusinessesPermitted = true,
                                AllProductsPermitted = true,
                                AllTerminalPermitted = true,
                                PermittedBusinessList = new List<PermittedBusinessSoftSrv>() 
                                        {
                                            new PermittedBusinessSoftSrv()
                                                 {
                                                    Id = 0,
                                                    Name = "string",
                                                    ImageInfo = new BusinessImageInfoSrv() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        HashCode = "string",
                                                        Description = "string",
                                                        ActualWidth = 0,
                                                        ActualHeight = 0,
                                                        Width = 0,
                                                        Height = 0
                                                    },
                                                    Image = "string",
                                                    NumOfProducts = 0,
                                                    Rate = new RateSrv() 
                                                    {
                                                        MyRate = 0,
                                                        Rate = 0,
                                                        RateCount = 0
                                                    },
                                                    Sheba = "string",
                                                    Phone = "string",
                                                    ServiceCallName = "string",
                                                    SsoId = "string"
                                                }

                                        },
                                PermittedProductList = new List<ProductShortSrv>()  
                                    {
                                        new ProductShortSrv()
                                            {
                                                Id = 0,
                                                Name = "string",
                                                Description = "string",
                                                Price = 0,
                                                AttributeValues = new List<AttributeValueSrv>()
                                                    {
                                                        new AttributeValueSrv()
                                                                {
                                                                    Code = "string",
                                                                    Name = "string",
                                                                    Value = "string"
                                                                }
                                                    },
                                                TemplateCode = "string",
                                                Currency = new CurrencySrv() 
                                                    {
                                                        Name = "string",
                                                        Code = "string"
                                                    },
                                                Business = new ProductShortBusinessSoftSrv() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        ImageInfo = new BusinessImageInfoSrv() 
                                                            {
                                                                Id = 0,
                                                                Name = "string",
                                                                HashCode = "string",
                                                                Description = "string",
                                                                ActualWidth = 0,
                                                                ActualHeight = 0,
                                                                Width = 0,
                                                                Height = 0
                                                            },
                                                        Image = "string",
                                                        NumOfProducts = 0,
                                                        Rate = new RateSrv() 
                                                            {
                                                                MyRate = 0,
                                                                Rate = 0,
                                                                RateCount = 0
                                                            },
                                                        Sheba = "string",
                                                        Phone = "string",
                                                        ServiceCallName = "string",
                                                        SsoId = "string"
                                                    }
                                            }

                                    },
                                PermittedContactTypeList = new List<ContactTypeSrv>() 
                                    {
                                        new ContactTypeSrv()
                                            {
                                                Id = 0,
                                                Code = "string",
                                                Name = "string",
                                                OwnerId = 0,
                                                CreationDate = "2021-10-26T06:45:57.930Z",
                                                UserId = 0,
                                                Access = "string",
                                                Cancelable = true,
                                                Scopes = new List<string>()
                                                {
                                                    "string"
                                                }
                                            }
                                    },
                                PermittedTerminalList = new List<CmsTerminalSrv>() 
                                    {
                                        new CmsTerminalSrv()
                                                {
                                                    Id = 0,
                                                    TerminalNumber = 0,
                                                    CreationDate = 0,
                                                    Name = "string"
                                                }
                                    },
                                LoanGrantorCeiling = 0,
                                MaxBreathingPeriodType = "string",
                                MaxBreathingPeriodCount = 0,
                                DefaultPlan = new DefaultPlanLoanPlanSrv()
                                {
                                    Id = 0,
                                    Name = "string",
                                    Script = "string",
                                    CreationDate = 0,
                                    Creator = new LoanPlanCreatorUserSrv() 
                                    {
                                        Id = 0,
                                        Name = "string",
                                        SsoId = "string",
                                        SsoIssuerCode = 0,
                                        ProfileImage = "string"
                                    },
                                    Active = true,
                                    InterestRate = 0,
                                    PenaltyScript = "string",
                                    CardAccountGroupCode = "string",
                                    Default = true
                                },
                                EndDate = 0,
                                OwnerUser = new OwnerUserSrv() 
                                {
                                    Id = 0,
                                    Name = "string",
                                    SsoId = "string",
                                    SsoIssuerCode = 0,
                                    ProfileImage = "string"
                                },
                                InquiryNeededList = new List<string> 
                                {
                                    "string"
                                },
                                InquiryPriorities = new List<long>
                                {
                                    RandomGenerator.LongMaker.Get(),
                                    RandomGenerator.LongMaker.Get(),
                                    RandomGenerator.LongMaker.Get()
                                },
                                AutoPayInstallment = true,
                                SubscriptionVerificationNeeded = true,
                                RotativeCredit = true,
                                CardContractInfoSrv = new LoanCreditCardContractInfoSrv() 
                                    {
                                        CardCommissionRate = 0,
                                        CardSubscriptionAmount = 0,
                                        CashCardCommission = 0,
                                        CashCardCommissionPayer = new CashCardCommissionPayerUserSrv() 
                                        {
                                            Id = 0,
                                            Name = "string",
                                            SsoId = "string",
                                            SsoIssuerCode = 0,
                                            ProfileImage = "string"
                                        },
                                        CashCardGroup = "string",
                                        ContractRelatedUser = new ContractRelatedUserUserSrv() 
                                        {
                                            Id = 0,
                                            Name = "string",
                                            SsoId = "string",
                                            SsoIssuerCode = 0,
                                            ProfileImage = "string"
                                        }
                                    },
                                PrepaidRate = 0,
                                RegisterInBank = true,
                                RegisterInBankDuration = 0,
                                BankDetailInfoSrv = new LoanBankDetailInfoSrv() 
                                        {
                                            EconomicalSectionCode = "string",
                                            Amount = 0,
                                            Duration = 0,
                                            SpecialSanctionNumber = "string",
                                            ApprovalReference = "string",
                                            SanctionDuration = 0,
                                            ReasonTypeCode = "string",
                                            ResourceCode = 0,
                                            UseType = 0,
                                            ConsumptionPlaceCode = 0,
                                            IsicEconomicalSection = "string",
                                            IsicSubEconomicalSection = "string",
                                            LoanTypeCode = "string",
                                            MinimumTotalGrantAmount = 0
                                        },
                                PartialInstallmentPayment = true,
                                ExtendInfo = new LoanContractExtendInfoSrv() 
                                    {
                                        MaximumExtendingCount = 0,
                                        MinimumExtendingDuration = 0,
                                        MaximumExtendingDuration = 0,
                                        MinimumDueDateIntervalDuration = 0,
                                        ExtendedCommissionRate = 0,
                                        ExtendPayItem = new List<string>() 
                                        {
                                            "string"
                                        },
                                        DepositAccountNumber = "string"
                                    },
                                GrantorSupplyAmount = 0,
                                LinkForSendInSms = "string",
                                SubscriptionFeeAccountNumber = "string",
                                CommissionAccountNumber = "string",
                                CommissionPayTime = "string",
                                Name = "string",
                                UniqueId = "string",
                                Creator = new CreatorUserSrv() 
                                {
                                    Id = 0,
                                    Name = "string",
                                    SsoId = "string",
                                    SsoIssuerCode = 0,
                                    ProfileImage = "string"
                                },
                                Active = true,
                                ParentContract = new ParentLoanContractSoftSrv() 
                                    {
                                        Id = 0,
                                        Guarantor = "string",
                                        Name = "string",
                                        Grantor = new LoanContractSoftLoanGrantorSrv() 
                                            {
                                                Id = 0,
                                                Business = new LoanGrantorBusinessSoftSrv()
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        ImageInfo = new BusinessImageInfoSrv 
                                                        {
                                                            Id = 0,
                                                            Name = "string",
                                                            HashCode = "string",
                                                            Description = "string",
                                                            ActualWidth = 0,
                                                            ActualHeight = 0,
                                                            Width = 0,
                                                            Height = 0
                                                        },
                                                        Image = "string",
                                                        NumOfProducts = 0,
                                                        Rate = new RateSrv() 
                                                        {
                                                            MyRate = 0,
                                                            Rate = 0,
                                                            RateCount = 0
                                                        },
                                                        Sheba = "string",
                                                        Phone = "string",
                                                        ServiceCallName = "string",
                                                        SsoId = "string"
                                                    },
                                                SupplyAmountTypeCode = "string",
                                                SupplyAmountValue = "string",
                                                Enable = true,
                                                Guild = new Guild() 
                                                {
                                                    Id = 0,
                                                    Name = "string",
                                                    Code = "string",
                                                    ImageInfo = new GuildImageInfoSrv() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        HashCode=  "string",
                                                        Description = "string",
                                                        ActualWidth = 0,
                                                        ActualHeight = 0,
                                                        Width = 0,
                                                        Height = 0
                                                    },
                                                    Selected = true
                                                },
                                                InterestGuild = new InterestGuild() 
                                                {
                                                    Id = 0,
                                                    Name = "string",
                                                    Code = "string",
                                                    ImageInfo = new GuildImageInfoSrv() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        HashCode = "string",
                                                        Description = "string",
                                                        ActualWidth = 0,
                                                        ActualHeight = 0,
                                                        Width = 0,
                                                        Height = 0
                                                    },
                                                    Selected = true
                                                },
                                                PenaltyGuild = new PenaltyGuild() 
                                                {
                                                    Id = 0,
                                                    Name = "string",
                                                    Code = "string",
                                                    ImageInfo = new GuildImageInfoSrv() 
                                                    {
                                                        Id = 0,
                                                        Name = "string",
                                                        HashCode = "string",
                                                        Description = "string",
                                                        ActualWidth = 0,
                                                        ActualHeight = 0,
                                                        Width = 0,
                                                        Height = 0
                                                    },
                                                    Selected = true
                                                }
                                            },
                                        LoanGrantorCeiling = 0,
                                        CreationDate = 0,
                                        EndDate = 0,
                                        Active = true,
                                        VersionNumber = "string",
                                        CommissionRate = 0
                                    },
                                SubContract = new List<SubLoanContractSoftSrv>() 
                                    {
                                        new SubLoanContractSoftSrv()
                                            {
                                                Id = 0,
                                                Guarantor = "string",
                                                Name = "string",
                                                Grantor = new LoanContractSoftLoanGrantorSrv() 
                                                    {
                                                        Id = 0,
                                                        Business = new LoanGrantorBusinessSoftSrv() 
                                                            {
                                                                Id = 0,
                                                                Name = "string",
                                                                ImageInfo = new BusinessImageInfoSrv() 
                                                                    {
                                                                        Id = 0,
                                                                        Name = "string",
                                                                        HashCode = "string",
                                                                        Description = "string",
                                                                        ActualWidth = 0,
                                                                        ActualHeight = 0,
                                                                        Width = 0,
                                                                        Height = 0
                                                                    }, 
                                                                Image = "string",
                                                                NumOfProducts = 0,
                                                                Rate = new RateSrv() 
                                                                {
                                                                    MyRate = 0,
                                                                    Rate = 0,
                                                                    RateCount = 0
                                                                },
                                                                Sheba = "string",
                                                                Phone = "string",
                                                                ServiceCallName = "string",
                                                                SsoId = "string"
                                                            },
                                                        SupplyAmountTypeCode = "string",
                                                        SupplyAmountValue = "string",
                                                        Enable = true,
                                                        Guild = new Guild() 
                                                            {
                                                                Id = 0,
                                                                Name = "string",
                                                                Code = "string",
                                                                ImageInfo = new GuildImageInfoSrv() 
                                                                {
                                                                    Id = 0,
                                                                    Name = "string",
                                                                    HashCode = "string",
                                                                    Description = "string",
                                                                    ActualWidth = 0,
                                                                    ActualHeight = 0,
                                                                    Width = 0,
                                                                    Height = 0
                                                                },
                                                                Selected = true
                                                            },
                                                        InterestGuild = new InterestGuild() 
                                                            {
                                                                Id = 0,
                                                                Name = "string",
                                                                Code = "string",
                                                                ImageInfo = new GuildImageInfoSrv() 
                                                                    {
                                                                        Id = 0,
                                                                        Name = "string",
                                                                        HashCode = "string",
                                                                        Description = "string",
                                                                        ActualWidth = 0,
                                                                        ActualHeight = 0,
                                                                        Width = 0,
                                                                        Height = 0
                                                                    },
                                                                Selected = true
                                                            },
                                                        PenaltyGuild = new PenaltyGuild()
                                                            {
                                                                Id = 0,
                                                                Name = "string",
                                                                Code = "string",
                                                                ImageInfo = new GuildImageInfoSrv() 
                                                                    {
                                                                        Id = 0,
                                                                        Name = "string",
                                                                        HashCode = "string",
                                                                        Description = "string",
                                                                        ActualWidth = 0,
                                                                        ActualHeight = 0,
                                                                        Width = 0,
                                                                        Height = 0
                                                                    },
                                                                Selected = true
                                                            }
                                                    },
                                                LoanGrantorCeiling = 0,
                                                CreationDate = 0,
                                                EndDate = 0,
                                                Active = true,
                                                VersionNumber = "string",
                                                CommissionRate = 0
                                        }
                                    },
                                ContractSubscriptionFee = 0,
                                MinAcceptableRank = 0
                            }
                        }

            };
        }
    }
}
