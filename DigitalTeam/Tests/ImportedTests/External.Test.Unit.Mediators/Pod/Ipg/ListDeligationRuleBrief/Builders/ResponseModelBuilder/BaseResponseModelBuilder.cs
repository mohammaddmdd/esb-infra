using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Test.Unit.Mediators.Pod.Ipg.ListDeligationRuleBrief.Builders.ResponseModelBuilder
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
                Result = new List<DelegationRuleShortSrv>
                {
                    new DelegationRuleShortSrv
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Hash = RandomGenerator.StringMaker.Get(),
                        Active = true,
                        Amount = RandomGenerator.DecimalMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        CreationDate = RandomGenerator.LongMaker.Get(),
                        Period = "DAY_PERIOD",
                        PeriodCount = RandomGenerator.IntegerMaker.Get(),
                        StartDate = RandomGenerator.LongMaker.Get(),
                        ExpireDate = RandomGenerator.LongMaker.Get(),
                        OwnerUser = new UserSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get()
                        },
                        OwnerGuild = new GuildSrv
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
                            Selected = RandomGenerator.BoolMaker.Get()
                        },
                        OwnerWallet = RandomGenerator.StringMaker.Get(),
                        User = new UserSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get()
                        },
                        PermittedGuildList = new List<GuildSrv>
                        {
                            new GuildSrv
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
                            Selected = RandomGenerator.BoolMaker.Get()
                            }
                        },
                        PermittedBusinessList = new List<BusinessSoftSrv>
                        {
                            new BusinessSoftSrv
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
                                        MyRate = RandomGenerator.DecimalMaker.Get(),
                                        Rate = RandomGenerator.DecimalMaker.Get(),
                                        RateCount = RandomGenerator.LongMaker.Get()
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
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                Price = RandomGenerator.DecimalMaker.Get(),
                                AttributeValues = new List<AttributeValueSrv>
                                {
                                    new AttributeValueSrv
                                    {
                                        Code = RandomGenerator.StringMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        Value = RandomGenerator.StringMaker.Get()
                                    }
                                },
                                TemplateCode = RandomGenerator.StringMaker.Get(),
                                Currency = new CurrencySrv
                                {
                                        Code = RandomGenerator.StringMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get()
                                },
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
                                }
                            }
                        },
                        AllGuildsPermitted = RandomGenerator.BoolMaker.Get(),
                        AllBusinessesPermitted = RandomGenerator.BoolMaker.Get(),
                        AllProductsPermitted = RandomGenerator.BoolMaker.Get(),
                        Currency = new CurrencySrv
                        {
                           Code = RandomGenerator.StringMaker.Get(),
                           Name = RandomGenerator.StringMaker.Get()
                        },
                        UsedAmount = RandomGenerator.DecimalMaker.Get(),
                        RemainingAmount = RandomGenerator.DecimalMaker.Get(),
                        StatementSrv = new DelegationRuleStatementSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            UsePeriod = RandomGenerator.StringMaker.Get(),
                            UsePeriodCount = RandomGenerator.IntegerMaker.Get(),
                            MaxTryCount = RandomGenerator.IntegerMaker.Get()
                        },
                        Transferred = RandomGenerator.BoolMaker.Get(),
                        TargetUser = new UserSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get()
                        },
                        CreditBlock = new CreditBlockSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            BusinessIds = RandomGenerator.ListMaker.GetLong().ToArray(),
                            ProductIds = RandomGenerator.ListMaker.GetLong().ToArray(),
                            GuildCodes = new List<GuildSrv>
                            {
                                new GuildSrv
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
                                    Selected = RandomGenerator.BoolMaker.Get()
                                }
                            },
                            HashCode = RandomGenerator.StringMaker.Get(),
                            UserSrv = new UserSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get(),
                                SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                ProfileImage = RandomGenerator.StringMaker.Get()
                            },
                            Creator = new UserSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get(),
                                SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                ProfileImage = RandomGenerator.StringMaker.Get()
                            },
                            CreatorId = RandomGenerator.LongMaker.Get(),
                            UsedAmount = RandomGenerator.DecimalMaker.Get(),
                            RemainingAmount = RandomGenerator.DecimalMaker.Get(),
                            CreateDate = RandomGenerator.StringMaker.Get(),
                            UnBlockDate = RandomGenerator.StringMaker.Get(),
                            BlockInfoSrvList = new List<BlockInfoSrv>
                            {
                                new BlockInfoSrv
                                {
                                   Id = RandomGenerator.LongMaker.Get(),
                                   Currency = new CurrencySrv
                                   {
                                        Code = RandomGenerator.StringMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get()
                                   },
                                   Status = RandomGenerator.StringMaker.Get(),
                                   Type = RandomGenerator.StringMaker.Get(),
                                   Amount = RandomGenerator.DecimalMaker.Get(),
                                   CreationDate = RandomGenerator.LongMaker.Get(),
                                   Issuer = new UserSrv
                                   {
                                       Id = RandomGenerator.LongMaker.Get(),
                                       Name = RandomGenerator.StringMaker.Get(),
                                       SsoId = RandomGenerator.StringMaker.Get(),
                                       SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                       ProfileImage = RandomGenerator.StringMaker.Get()
                                   },
                                   SrcWallet = RandomGenerator.StringMaker.Get(),
                                   SrcGuild = new GuildSrv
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
                                       Selected = RandomGenerator.BoolMaker.Get()
                                   },
                                   UnblockAmount = RandomGenerator.DecimalMaker.Get(),
                                   Description = RandomGenerator.StringMaker.Get(),
                                   UniqueId  = RandomGenerator.StringMaker.Get(),
                                   UnblockInfoSrvList = new List<UnblockInfoSrv>
                                   {
                                       new UnblockInfoSrv
                                       {
                                           Id = RandomGenerator.LongMaker.Get(),
                                           CreationDate = RandomGenerator.LongMaker.Get(),
                                           Issuer = new UserSrv
                                           {
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(),
                                               SsoId = RandomGenerator.StringMaker.Get(),
                                               SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                               ProfileImage = RandomGenerator.StringMaker.Get()
                                           },
                                           Description = RandomGenerator.StringMaker.Get(),
                                           UnblockInfoLetterSrv = new LetterSrv
                                           {
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Title = RandomGenerator.StringMaker.Get(),
                                               Number = RandomGenerator.StringMaker.Get(),
                                               LetterDate = RandomGenerator.LongMaker.Get(),
                                               ReceiptDate = RandomGenerator.LongMaker.Get(),
                                               Description = RandomGenerator.StringMaker.Get(),
                                               Cause = RandomGenerator.StringMaker.Get(),
                                               FileAddress = RandomGenerator.StringMaker.Get()
                                           }
                                       }
                                   },
                                   BlockedUser = new UserSrv
                                   {
                                       Id = RandomGenerator.LongMaker.Get(),
                                       Name = RandomGenerator.StringMaker.Get(),
                                       SsoId = RandomGenerator.StringMaker.Get(),
                                       SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                       ProfileImage = RandomGenerator.StringMaker.Get()
                                   },
                                   LetterInfo = new LetterSrv
                                   {
                                       Id = RandomGenerator.LongMaker.Get(),
                                       Title = RandomGenerator.StringMaker.Get(),
                                       Number = RandomGenerator.StringMaker.Get(),
                                       LetterDate = RandomGenerator.LongMaker.Get(),
                                       ReceiptDate = RandomGenerator.LongMaker.Get(),
                                       Description = RandomGenerator.StringMaker.Get(),
                                       Cause = RandomGenerator.StringMaker.Get(),
                                       FileAddress = RandomGenerator.StringMaker.Get()
                                   },
                                   WillBeBlockAmount = RandomGenerator.DecimalMaker.Get(),
                                   Wallet = new WalletSrv
                                   {
                                       Name = RandomGenerator.StringMaker.Get(),
                                       Code = RandomGenerator.StringMaker.Get(),
                                   },
                                   BlockEndDate = RandomGenerator.LongMaker.Get(),
                                   CauseType = RandomGenerator.StringMaker.Get(),
                                   PaymentNumber = RandomGenerator.StringMaker.Get(),
                                   PaymentToolType = RandomGenerator.StringMaker.Get(),
                                }
                            },
                            PaymentTerminalType = RandomGenerator.StringMaker.Get(),
                            Username = RandomGenerator.StringMaker.Get(),
                            MaskedCellPhoneNumber = RandomGenerator.StringMaker.Get(),
                            Caller = new UserSrv
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get(),
                                SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                ProfileImage = RandomGenerator.StringMaker.Get()
                            }
                        },
                        UniqueId = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Default = RandomGenerator.BoolMaker.Get()
                    }
                }
            };
        }
    }
}
