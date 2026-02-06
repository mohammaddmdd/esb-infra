using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels;

namespace Test.Unit.Mediators.Pod.Ipg.IssueLoanPrimaryAmountInvoice.Builders.ResponseModelBuilder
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
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.IntegerMaker.Get(),
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(15),
                Result = new ResultInvoiceSrv
                {
                    Id = RandomGenerator.LongMaker.Get(),
                    TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                    DelegationAmount = RandomGenerator.LongMaker.Get(),
                    TotalAmount = RandomGenerator.LongMaker.Get(),
                    PayableAmount = RandomGenerator.LongMaker.Get(),
                    Vat = RandomGenerator.LongMaker.Get(),
                    IssuanceDate = null,
                    DeliveryDate = null,
                    BillNumber = RandomGenerator.StringMaker.Get(),
                    PaymentBillNumber = RandomGenerator.StringMaker.GetNumeric(8),
                    UniqueNumber = RandomGenerator.StringMaker.Get(),
                    Description = RandomGenerator.StringMaker.Get(),
                    PaymentDate = null,
                    Payed = RandomGenerator.BoolMaker.Get(),
                    Serial = RandomGenerator.LongMaker.Get(),
                    Canceled = RandomGenerator.BoolMaker.Get(),
                    CancelDate = null,
                    Business = new ResultBusinessSoftSrv
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(10),
                        Image = RandomGenerator.StringMaker.Get(100),
                        NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                        Rate = new ResultRateSrv
                        {
                            Rate = RandomGenerator.LongMaker.Get(),
                            RateCount = RandomGenerator.LongMaker.Get(),
                            MyRate = RandomGenerator.DecimalMaker.Get()
                        },
                        Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                        SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                        ImageInfo = new ResultImageInfoSrv()
                        {
                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                            Height = RandomGenerator.IntegerMaker.Get(),
                            Width = RandomGenerator.IntegerMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                        },
                        Phone = RandomGenerator.StringMaker.GetNumeric(11),
                        ServiceCallName = RandomGenerator.StringMaker.Get(),
                    },
                    InvoiceItemSrvs = new List<ResultInvoiceItemSrv> {
                        new ResultInvoiceItemSrv()
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Amount = RandomGenerator.LongMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            Quantity = RandomGenerator.LongMaker.Get(),
                            Discount = RandomGenerator.LongMaker.Get(),
                            VoucherUsageSrvs = new List<ResultVoucherUsageSrv>()
                            {
                                new ResultVoucherUsageSrv()
                                {
                                     Canceled = RandomGenerator.BoolMaker.Get(),
                                     ConsumDate = null,
                                     ConsumedAmount = RandomGenerator.DecimalMaker.Get(),
                                     Hash = RandomGenerator.StringMaker.Get(),
                                     UsedAmount = RandomGenerator.DecimalMaker.Get(),
                                     UserSrv = new ResultUserSrv()
                                     {
                                         Id = RandomGenerator.LongMaker.Get(),
                                         Name = RandomGenerator.StringMaker.Get(10),
                                         SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                                         SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                         ProfileImage = RandomGenerator.StringMaker.Get()
                                     },
                                      VoucherShorterSrv = new ResultVoucherShorterSrv()
                                      {
                                           Active = RandomGenerator.BoolMaker.Get(),
                                           CreationDate = null,
                                           CreditAmount= RandomGenerator.DecimalMaker.Get(),
                                           Description = RandomGenerator.StringMaker.Get(),
                                           DiscountPercentage = RandomGenerator.LongMaker.Get(),
                                           ExpireDate = null,
                                           Hash = RandomGenerator.StringMaker.Get(),
                                           Id = RandomGenerator.LongMaker.Get(),
                                           Name = RandomGenerator.StringMaker.Get(),
                                           PerUserUsageLimitCount = RandomGenerator.IntegerMaker.Get(),
                                           Type = RandomGenerator.IntegerMaker.Get(),
                                           Used = RandomGenerator.BoolMaker.Get(),
                                           UsedAmount =RandomGenerator.DecimalMaker.Get()
                                      }
                                }
                            },
                            ProductShortSrv = new ResultProductShortSrv()
                            {
                                AttributeValues = new List<ResultAttributeValueSrv>()
                                {
                                    new ResultAttributeValueSrv()
                                    {
                                         Code = RandomGenerator.StringMaker.Get(),
                                         Name = RandomGenerator.StringMaker.Get(),
                                         Value = RandomGenerator.StringMaker.Get()
                                    }
                                },
                                Business = new ResultBusinessSoftSrv()
                                {
                                     Id = RandomGenerator.LongMaker.Get(),
                                     Name = RandomGenerator.StringMaker.Get(10),
                                     Image = RandomGenerator.StringMaker.Get(100),
                                     NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                     Rate = new ResultRateSrv
                                     {
                                         Rate = RandomGenerator.LongMaker.Get(),
                                         RateCount = RandomGenerator.LongMaker.Get(),
                                         MyRate = RandomGenerator.DecimalMaker.Get()
                                     },
                                     Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                                     SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                                     ImageInfo = new ResultImageInfoSrv()
                                     {
                                         ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                         ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                         Height = RandomGenerator.IntegerMaker.Get(),
                                         Width = RandomGenerator.IntegerMaker.Get(),
                                         Description = RandomGenerator.StringMaker.Get(),
                                         HashCode = RandomGenerator.StringMaker.Get(),
                                         Id = RandomGenerator.LongMaker.Get(),
                                         Name = RandomGenerator.StringMaker.Get(),
                                     },
                                     Phone = RandomGenerator.StringMaker.GetNumeric(11),
                                     ServiceCallName = RandomGenerator.StringMaker.Get()
                                },
                                Currency = new ResultCurrencySrv()
                                {
                                      Code = RandomGenerator.StringMaker.Get(),
                                      Name = RandomGenerator.StringMaker.Get()
                                },
                                Description = RandomGenerator.StringMaker.Get(),
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                Price = RandomGenerator.DecimalMaker.Get(),
                                TemplateCode = RandomGenerator.StringMaker.Get()
                            },
                             ProductSrv = new ResultProductSrv()
                             {
                                  NumOfComments = RandomGenerator.LongMaker.Get(),
                                  AllowUserInvoice = RandomGenerator.BoolMaker.Get(),
                                  AllowUserPrice = RandomGenerator.BoolMaker.Get(),
                                  AttributeValues = new List<ResultAttributeValueSrv>()
                                  {
                                        new ResultAttributeValueSrv()
                                        {
                                             Code = RandomGenerator.StringMaker.Get(),
                                             Name = RandomGenerator.StringMaker.Get(),
                                             Value = RandomGenerator.StringMaker.Get()
                                        }
                                  },
                                  AvailableCount = RandomGenerator.DecimalMaker.Get(),
                                  Business = new ResultBusinessSoftSrv()
                                  {
                                      Id = RandomGenerator.LongMaker.Get(),
                                      Name = RandomGenerator.StringMaker.Get(10),
                                      Image = RandomGenerator.StringMaker.Get(100),
                                      NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                      Rate = new ResultRateSrv
                                      {
                                          Rate = RandomGenerator.LongMaker.Get(),
                                          RateCount = RandomGenerator.LongMaker.Get(),
                                          MyRate = RandomGenerator.DecimalMaker.Get()
                                      },
                                      Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                                      SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                                      ImageInfo = new ResultImageInfoSrv()
                                      {
                                          ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                          ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                          Height = RandomGenerator.IntegerMaker.Get(),
                                          Width = RandomGenerator.IntegerMaker.Get(),
                                          Description = RandomGenerator.StringMaker.Get(),
                                          HashCode = RandomGenerator.StringMaker.Get(),
                                          Id = RandomGenerator.LongMaker.Get(),
                                          Name = RandomGenerator.StringMaker.Get()
                                      },
                                      Phone = RandomGenerator.StringMaker.GetNumeric(11),
                                      ServiceCallName = RandomGenerator.StringMaker.Get()
                                  },
                                  CanComment = RandomGenerator.BoolMaker.Get(),
                                  CanLike = RandomGenerator.BoolMaker.Get(),
                                  CanRate = RandomGenerator.BoolMaker.Get(),
                                  CategoryList = RandomGenerator.ListMaker.GetString(),
                                  Content = RandomGenerator.StringMaker.Get(),
                                  Currency = new ResultCurrencySrv()
                                  {
                                       Code = RandomGenerator.StringMaker.Get(),
                                       Name = RandomGenerator.StringMaker.Get()
                                  },
                                   Description = RandomGenerator.StringMaker.Get(),
                                   Discount = RandomGenerator.DecimalMaker.Get(),
                                   Enable = RandomGenerator.BoolMaker.Get(),
                                   EntityId = RandomGenerator.LongMaker.Get(),
                                   ForwardedId = RandomGenerator.LongMaker.Get(),
                                   Guild = new ResultGuildSrv()
                                   {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        Name = RandomGenerator.StringMaker.Get(),
                                        Code = RandomGenerator.StringMaker.Get(),
                                        ImageInfo = new ResultImageInfoSrv()
                                        {
                                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                            Height = RandomGenerator.IntegerMaker.Get(),
                                            Width = RandomGenerator.IntegerMaker.Get(),
                                            Description = RandomGenerator.StringMaker.Get(),
                                            HashCode = RandomGenerator.StringMaker.Get(),
                                            Id = RandomGenerator.LongMaker.Get(),
                                            Name = RandomGenerator.StringMaker.Get()
                                        },
                                        Selected = RandomGenerator.BoolMaker.Get()
                                   },
                                   Hide = RandomGenerator.BoolMaker.Get(),
                                   Id = RandomGenerator.LongMaker.Get(),
                                   Latitude = RandomGenerator.DecimalMaker.Get(),
                                   LgContent = RandomGenerator.StringMaker.Get(),
                                   Longitude = RandomGenerator.DecimalMaker.Get(),
                                   Metadata = RandomGenerator.StringMaker.Get(),
                                   Name = RandomGenerator.StringMaker.Get(),
                                   NumOfDisLikes = RandomGenerator.LongMaker.Get(),
                                   NumOfFavorites = RandomGenerator.LongMaker.Get(),
                                   NumOfLikes = RandomGenerator.LongMaker.Get(),
                                   NumOfShare = RandomGenerator.LongMaker.Get(),
                                   ParentProduct = new ResultProductShortSrv()
                                   {
                                          AttributeValues = new List<ResultAttributeValueSrv>()
                                          {
                                              new ResultAttributeValueSrv()
                                              {
                                                   Code = RandomGenerator.StringMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get(),
                                                   Value = RandomGenerator.StringMaker.Get()
                                              }
                                          },
                                          Business = new ResultBusinessSoftSrv()
                                          {
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(10),
                                               Image = RandomGenerator.StringMaker.Get(100),
                                               NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                               Rate = new ResultRateSrv
                                               {
                                                   Rate = RandomGenerator.LongMaker.Get(),
                                                   RateCount = RandomGenerator.LongMaker.Get(),
                                                   MyRate = RandomGenerator.DecimalMaker.Get()
                                               },
                                               Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                                               SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                                               ImageInfo = new ResultImageInfoSrv()
                                               {
                                                   ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                   ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                   Height = RandomGenerator.IntegerMaker.Get(),
                                                   Width = RandomGenerator.IntegerMaker.Get(),
                                                   Description = RandomGenerator.StringMaker.Get(),
                                                   HashCode = RandomGenerator.StringMaker.Get(),
                                                   Id = RandomGenerator.LongMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get()
                                               },
                                               Phone = RandomGenerator.StringMaker.GetNumeric(11),
                                               ServiceCallName = RandomGenerator.StringMaker.Get()
                                          },
                                          Currency = new ResultCurrencySrv()
                                          {
                                                Code = RandomGenerator.StringMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get()
                                          },
                                          Description = RandomGenerator.StringMaker.Get(),
                                          Id = RandomGenerator.LongMaker.Get(),
                                          Name = RandomGenerator.StringMaker.Get(),
                                          Price = RandomGenerator.DecimalMaker.Get(),
                                          TemplateCode = RandomGenerator.StringMaker.Get()
                                   },
                                   PreferredTaxRate = RandomGenerator.DecimalMaker.Get(),
                                   Preview = RandomGenerator.StringMaker.Get(),
                                   PreviewInfo = new ResultImageInfoSrv()
                                   {
                                       ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                       ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                       Height = RandomGenerator.IntegerMaker.Get(),
                                       Width = RandomGenerator.IntegerMaker.Get(),
                                       Description = RandomGenerator.StringMaker.Get(),
                                       HashCode = RandomGenerator.StringMaker.Get(),
                                       Id = RandomGenerator.LongMaker.Get(),
                                       Name = RandomGenerator.StringMaker.Get()
                                   },
                                   Price = RandomGenerator.DecimalMaker.Get(),
                                   ProductGroup = new ResultProductGroupSrv()
                                   {
                                        Id = RandomGenerator.LongMaker.Get(),
                                        SharedAttributeCodes = RandomGenerator.ListMaker.GetString()
                                   },
                                   Rate = new ResultRateSrv()
                                   {
                                       Rate = RandomGenerator.LongMaker.Get(),
                                       RateCount = RandomGenerator.LongMaker.Get(),
                                       MyRate = RandomGenerator.DecimalMaker.Get()
                                   },
                                   RelatedProductsId = RandomGenerator.ListMaker.GetLong(),
                                   RepliedItemSrv = new ResultItemSrv()
                                   {
                                        AttributeValues = new List<ResultAttributeValueSrv>()
                                        {
                                            new ResultAttributeValueSrv()
                                            {
                                                 Code = RandomGenerator.StringMaker.Get(),
                                                 Name = RandomGenerator.StringMaker.Get(),
                                                 Value = RandomGenerator.StringMaker.Get()
                                            }
                                        },
                                        Business = new ResultBusinessSoftSrv()
                                        {
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(10),
                                               Image = RandomGenerator.StringMaker.Get(100),
                                               NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                               Rate = new ResultRateSrv
                                               {
                                                   Rate = RandomGenerator.LongMaker.Get(),
                                                   RateCount = RandomGenerator.LongMaker.Get(),
                                                   MyRate = RandomGenerator.DecimalMaker.Get()
                                               },
                                               Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                                               SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                                               ImageInfo = new ResultImageInfoSrv()
                                               {
                                                   ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                   ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                   Height = RandomGenerator.IntegerMaker.Get(),
                                                   Width = RandomGenerator.IntegerMaker.Get(),
                                                   Description = RandomGenerator.StringMaker.Get(),
                                                   HashCode = RandomGenerator.StringMaker.Get(),
                                                   Id = RandomGenerator.LongMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get()
                                               },
                                               Phone = RandomGenerator.StringMaker.GetNumeric(11),
                                               ServiceCallName = RandomGenerator.StringMaker.Get()
                                          },
                                         CanComment = RandomGenerator.BoolMaker.Get(),
                                         CanLike = RandomGenerator.BoolMaker.Get(),
                                         CanRate = RandomGenerator.BoolMaker.Get(),
                                         Enable = RandomGenerator.BoolMaker.Get(),
                                         EntityId = RandomGenerator.LongMaker.Get(),
                                         ForwardedId = RandomGenerator.LongMaker.Get(),
                                         Hide = RandomGenerator.BoolMaker.Get(),
                                         Id = RandomGenerator.LongMaker.Get(),
                                         Latitude = RandomGenerator.DecimalMaker.Get(),
                                         LgContent = RandomGenerator.StringMaker.Get(),
                                         Longitude = RandomGenerator.DecimalMaker.Get(),
                                         Metadata = RandomGenerator.StringMaker.Get(),
                                         NumOfComments = RandomGenerator.LongMaker.Get(),
                                         NumOfDisLikes = RandomGenerator.LongMaker.Get(),
                                         NumOfFavorites = RandomGenerator.LongMaker.Get(),
                                         NumOfLikes = RandomGenerator.LongMaker.Get(),
                                         NumOfShare = RandomGenerator.LongMaker.Get(),
                                         Rate = new ResultRateSrv()
                                         {
                                                Rate = RandomGenerator.LongMaker.Get(),
                                                RateCount = RandomGenerator.LongMaker.Get(),
                                                 MyRate = RandomGenerator.DecimalMaker.Get()
                                         },
                                         RepliedItemSrv = null,
                                         ReplyPostConfirmation = RandomGenerator.BoolMaker.Get(),
                                         Tags = RandomGenerator.ListMaker.GetString(),
                                         TagTrees = new List<ResultTagTreeSoftSrv>()
                                         {
                                             new ResultTagTreeSoftSrv()
                                             {
                                                  Code = RandomGenerator.StringMaker.Get(),
                                                  Id = RandomGenerator.LongMaker.Get(),
                                                  Name = RandomGenerator.StringMaker.Get()
                                             }
                                          },
                                          TemplateCode = RandomGenerator.StringMaker.Get(),
                                          TimelineId = RandomGenerator.LongMaker.Get(),
                                          Timestamp = RandomGenerator.LongMaker.Get(),
                                          UniqueId = RandomGenerator.StringMaker.Get(),
                                          UserPostInfo = new ResultUserPostInfoSrv()
                                          {
                                               Disliked = RandomGenerator.BoolMaker.Get(),
                                               Favorite = RandomGenerator.BoolMaker.Get(),
                                               Liked = RandomGenerator.BoolMaker.Get(),
                                               PostId = RandomGenerator.LongMaker.Get()
                                          },
                                          UserSrv = new ResultUserSrv()
                                          {
                                              Id = RandomGenerator.LongMaker.Get(),
                                              Name = RandomGenerator.StringMaker.Get(10),
                                              SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                                              SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                              ProfileImage = RandomGenerator.StringMaker.Get()
                                          },
                                          Version = RandomGenerator.IntegerMaker.Get()
                                   },
                                   ReplyPostConfirmation = RandomGenerator.BoolMaker.Get(),
                                   Tags = RandomGenerator.ListMaker.GetString(),
                                   TagTrees = new List<ResultTagTreeSoftSrv>()
                                   {
                                        new ResultTagTreeSoftSrv()
                                        {
                                             Code = RandomGenerator.StringMaker.Get(),
                                             Id = RandomGenerator.LongMaker.Get(),
                                             Name = RandomGenerator.StringMaker.Get()
                                        }
                                   },
                                   TemplateCode = RandomGenerator.StringMaker.Get(),
                                   TimelineId = RandomGenerator.LongMaker.Get(),
                                   Timestamp = RandomGenerator.LongMaker.Get(),
                                   UniqueId = RandomGenerator.StringMaker.Get(),
                                   SaleInfo = new ResultSaleInfo()
                                   {
                                        DiscountPercent = RandomGenerator.DecimalMaker.Get(),
                                        EndDate = null,
                                        Id = RandomGenerator.LongMaker.Get(),
                                        StartDate = null,
                                        Type = RandomGenerator.StringMaker.Get()
                                   },
                                   SubProducts = new List<ResultSubProductSrv>()
                                   {
                                        new ResultSubProductSrv()
                                        {
                                             AttributeValues = new List<ResultAttributeValueSrv>()
                                             {
                                                 new ResultAttributeValueSrv()
                                                 {
                                                     Code = RandomGenerator.StringMaker.Get(),
                                                     Name = RandomGenerator.StringMaker.Get(),
                                                     Value = RandomGenerator.StringMaker.Get()
                                                 }
                                            },
                                            AvailableCount = RandomGenerator.DecimalMaker.Get(),
                                            Discount = RandomGenerator.DecimalMaker.Get(),
                                            Id = RandomGenerator.LongMaker.Get(),
                                            PreviewInfo = new ResultImageInfoSrv()
                                            {
                                                ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                Height = RandomGenerator.IntegerMaker.Get(),
                                                Width = RandomGenerator.IntegerMaker.Get(),
                                                Description = RandomGenerator.StringMaker.Get(),
                                                HashCode = RandomGenerator.StringMaker.Get(),
                                                Id = RandomGenerator.LongMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get()
                                            },
                                            Price = RandomGenerator.DecimalMaker.Get()
                                        }
                                   },
                                   Unlimited = RandomGenerator.BoolMaker.Get(),
                                   UserPostInfo = new ResultUserPostInfoSrv()
                                   {
                                        Disliked = RandomGenerator.BoolMaker.Get(),
                                        Favorite = RandomGenerator.BoolMaker.Get(),
                                        Liked = RandomGenerator.BoolMaker.Get(),
                                        PostId = RandomGenerator.LongMaker.Get()
                                   },
                                   UserSrv = new ResultUserSrv()
                                   {
                                       Id = RandomGenerator.LongMaker.Get(),
                                       Name = RandomGenerator.StringMaker.Get(10),
                                       SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                                       SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                        ProfileImage = RandomGenerator.StringMaker.Get()
                                   },
                                   Version = RandomGenerator.IntegerMaker.Get()
                             }
                        }
                    },
                    GuildSrv = new ResultGuildSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Code = RandomGenerator.StringMaker.Get(),
                        ImageInfo = new ResultImageInfoSrv()
                        {
                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                            Height = RandomGenerator.IntegerMaker.Get(),
                            Width = RandomGenerator.IntegerMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get()
                        },
                        Selected = RandomGenerator.BoolMaker.Get()
                    },
                    UserSrv = new ResultUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(10),
                        SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                        SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get()
                    },
                    CellphoneNumber = RandomGenerator.StringMaker.GetNumeric(10),
                    Closed = RandomGenerator.BoolMaker.Get(),
                    VerificationNeeded = RandomGenerator.BoolMaker.Get(),
                    CustomerInvoice = new ResultInvoiceSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                        DelegationAmount = RandomGenerator.LongMaker.Get(),
                        TotalAmount = RandomGenerator.LongMaker.Get(),
                        PayableAmount = RandomGenerator.LongMaker.Get(),
                        Vat = RandomGenerator.LongMaker.Get(),
                        IssuanceDate = null,
                        DeliveryDate = null,
                        PaymentBillNumber = RandomGenerator.StringMaker.Get(10),
                        UniqueNumber = RandomGenerator.StringMaker.GetNumeric(5),
                        Description = RandomGenerator.StringMaker.Get(30),
                        PaymentDate = null,
                        Payed = RandomGenerator.BoolMaker.Get(),
                        Serial = RandomGenerator.LongMaker.Get(),
                        Canceled = RandomGenerator.BoolMaker.Get(),
                        CancelDate = null,
                        Business = new ResultBusinessSoftSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            Image = RandomGenerator.StringMaker.Get(20),
                            NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                            Rate = new ResultRateSrv
                            {
                                Rate = RandomGenerator.LongMaker.Get(),
                                RateCount = RandomGenerator.LongMaker.Get(),
                                MyRate = RandomGenerator.DecimalMaker.Get()
                            },
                            Sheba = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                            ImageInfo = new ResultImageInfoSrv()
                            {
                                ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                Height = RandomGenerator.IntegerMaker.Get(),
                                Width = RandomGenerator.IntegerMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                HashCode = RandomGenerator.StringMaker.Get(),
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get()
                            },
                            Phone = RandomGenerator.StringMaker.GetNumeric(11),
                            ServiceCallName = RandomGenerator.StringMaker.Get()
                        },
                        InvoiceItemSrvs = new List<ResultInvoiceItemSrv>() {
                            new ResultInvoiceItemSrv()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Amount = RandomGenerator.LongMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                Quantity = RandomGenerator.LongMaker.Get(),
                                Discount = RandomGenerator.LongMaker.Get(),
                                VoucherUsageSrvs = new List<ResultVoucherUsageSrv>()
                                {
                                    new ResultVoucherUsageSrv()
                                    {
                                         Canceled = RandomGenerator.BoolMaker.Get(),
                                         ConsumDate = null,
                                         ConsumedAmount = RandomGenerator.DecimalMaker.Get(),
                                         Hash = RandomGenerator.StringMaker.Get(),
                                         UsedAmount = RandomGenerator.DecimalMaker.Get(),
                                         UserSrv = new ResultUserSrv()
                                         {
                                             Id = RandomGenerator.LongMaker.Get(),
                                             Name = RandomGenerator.StringMaker.Get(10),
                                             SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                                             SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                             ProfileImage = RandomGenerator.StringMaker.Get()
                                         },
                                          VoucherShorterSrv = new ResultVoucherShorterSrv()
                                          {
                                               Active = RandomGenerator.BoolMaker.Get(),
                                               CreationDate = null,
                                               CreditAmount= RandomGenerator.DecimalMaker.Get(),
                                               Description = RandomGenerator.StringMaker.Get(),
                                               DiscountPercentage = RandomGenerator.LongMaker.Get(),
                                               ExpireDate = null,
                                               Hash = RandomGenerator.StringMaker.Get(),
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(),
                                               PerUserUsageLimitCount = RandomGenerator.IntegerMaker.Get(),
                                               Type = RandomGenerator.IntegerMaker.Get(),
                                               Used = RandomGenerator.BoolMaker.Get(),
                                               UsedAmount =RandomGenerator.DecimalMaker.Get()
                                          }
                                    }
                                },
                                ProductShortSrv = new ResultProductShortSrv()
                                {
                                          AttributeValues = new List<ResultAttributeValueSrv>()
                                          {
                                              new ResultAttributeValueSrv()
                                              {
                                                   Code = RandomGenerator.StringMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get(),
                                                   Value = RandomGenerator.StringMaker.Get()
                                              }
                                          },
                                          Business = new ResultBusinessSoftSrv()
                                          {
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(10),
                                               Image = RandomGenerator.StringMaker.Get(100),
                                               NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                               Rate = new ResultRateSrv
                                               {
                                                   Rate = RandomGenerator.LongMaker.Get(),
                                                   RateCount = RandomGenerator.LongMaker.Get(),
                                                    MyRate = RandomGenerator.DecimalMaker.Get()
                                               },
                                               Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                                               SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                                               ImageInfo = new ResultImageInfoSrv()
                                               {
                                                   ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                   ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                   Height = RandomGenerator.IntegerMaker.Get(),
                                                   Width = RandomGenerator.IntegerMaker.Get(),
                                                   Description = RandomGenerator.StringMaker.Get(),
                                                   HashCode = RandomGenerator.StringMaker.Get(),
                                                   Id = RandomGenerator.LongMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get()
                                               },
                                               Phone = RandomGenerator.StringMaker.GetNumeric(11),
                                               ServiceCallName = RandomGenerator.StringMaker.Get()
                                          },
                                          Currency = new ResultCurrencySrv()
                                          {
                                                Code = RandomGenerator.StringMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get()
                                          },
                                          Description = RandomGenerator.StringMaker.Get(),
                                          Id = RandomGenerator.LongMaker.Get(),
                                          Name = RandomGenerator.StringMaker.Get(),
                                          Price = RandomGenerator.DecimalMaker.Get(),
                                          TemplateCode = RandomGenerator.StringMaker.Get()
                                },
                                ProductSrv = null
                            }
                        },
                        GuildSrv = new ResultGuildSrv()
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            Code = RandomGenerator.StringMaker.Get(),
                            ImageInfo = new ResultImageInfoSrv()
                            {
                                ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                Height = RandomGenerator.IntegerMaker.Get(),
                                Width = RandomGenerator.IntegerMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                HashCode = RandomGenerator.StringMaker.Get(),
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get()
                            },
                            Selected = RandomGenerator.BoolMaker.Get()
                        },
                        UserSrv = new ResultUserSrv()
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(5),
                            SsoId = RandomGenerator.StringMaker.GetNumeric(8),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get()
                        },
                        CellphoneNumber = RandomGenerator.StringMaker.GetNumeric(10),
                        Closed = RandomGenerator.BoolMaker.Get(),
                        VerificationNeeded = RandomGenerator.BoolMaker.Get(),
                        Safe = RandomGenerator.BoolMaker.Get(),
                        PostVoucherEnabled = RandomGenerator.BoolMaker.Get(),
                        ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                        IssuerSrv = new ResultUserSrv()
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get()
                        },
                        WillBeBlocked = RandomGenerator.BoolMaker.Get(),
                        WillBePaid = RandomGenerator.BoolMaker.Get(),
                        UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                        Withdrawable = RandomGenerator.BoolMaker.Get(),
                        ShaparakTransactionDate = null,
                        DepositId = RandomGenerator.StringMaker.Get(),
                        DepositBillId = RandomGenerator.StringMaker.Get(),
                        Edited = RandomGenerator.BoolMaker.Get(),
                        Waiting = RandomGenerator.BoolMaker.Get(),
                        SubInvoice = RandomGenerator.BoolMaker.Get(),
                        AddressSrv = new ResultAddressSrv()
                        {
                            Address = RandomGenerator.StringMaker.Get(),
                            Alley = RandomGenerator.StringMaker.Get(),
                            City = RandomGenerator.StringMaker.Get(),
                            Country = RandomGenerator.StringMaker.Get(),
                            Default = RandomGenerator.BoolMaker.Get(),
                            FaxNumber = RandomGenerator.StringMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Latitude = RandomGenerator.DecimalMaker.Get(),
                            Longitude = RandomGenerator.DecimalMaker.Get(),
                            MainStreet = RandomGenerator.StringMaker.Get(),
                            PhoneNumber = RandomGenerator.StringMaker.Get(),
                            Plaque = RandomGenerator.StringMaker.Get(),
                            Postalcode = RandomGenerator.StringMaker.Get(),
                            SimpleAddress = RandomGenerator.StringMaker.Get(),
                            State = RandomGenerator.StringMaker.Get(),
                            Title = RandomGenerator.StringMaker.Get(),
                            Type = RandomGenerator.StringMaker.Get(),
                            Unit = RandomGenerator.StringMaker.Get(),
                        },
                    },
                    SubInvoices = new List<ResultInvoiceSrv>() {
                        new ResultInvoiceSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                        DelegationAmount = RandomGenerator.LongMaker.Get(),
                        TotalAmount = RandomGenerator.LongMaker.Get(),
                        PayableAmount = RandomGenerator.LongMaker.Get(),
                        Vat = RandomGenerator.LongMaker.Get(),
                        IssuanceDate = null,
                        DeliveryDate = null,
                        BillNumber = RandomGenerator.StringMaker.Get(),
                        PaymentBillNumber = RandomGenerator.StringMaker.GetNumeric(5),
                        UniqueNumber = RandomGenerator.StringMaker.GetNumeric(5),
                        Description = RandomGenerator.StringMaker.Get(),
                        PaymentDate = null,
                        Payed = RandomGenerator.BoolMaker.Get(),
                        Serial = RandomGenerator.LongMaker.Get(),
                        Canceled = RandomGenerator.BoolMaker.Get(),
                        CancelDate = null,
                        Business = new ResultBusinessSoftSrv() {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Image = RandomGenerator.StringMaker.Get(),
                        NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                        Rate = new ResultRateSrv() {
                        Rate = RandomGenerator.LongMaker.Get(),
                        RateCount = RandomGenerator.LongMaker.Get(),
                        MyRate = RandomGenerator.DecimalMaker.Get()
                    },
                Sheba = RandomGenerator.StringMaker.Get(),
                SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                ImageInfo = new ResultImageInfoSrv()
                {
                               ActualHeight = RandomGenerator.IntegerMaker.Get(),
                               ActualWidth = RandomGenerator.IntegerMaker.Get(),
                               Height = RandomGenerator.IntegerMaker.Get(),
                               Width = RandomGenerator.IntegerMaker.Get(),
                               Description = RandomGenerator.StringMaker.Get(),
                               HashCode = RandomGenerator.StringMaker.Get(),
                               Id = RandomGenerator.LongMaker.Get(),
                               Name = RandomGenerator.StringMaker.Get()
                },
                Phone = RandomGenerator.StringMaker.GetNumeric(11),
                ServiceCallName = RandomGenerator.StringMaker.Get()
                },
                        InvoiceItemSrvs = new List<ResultInvoiceItemSrv>() {
                            new ResultInvoiceItemSrv()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Amount = RandomGenerator.LongMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                Quantity = RandomGenerator.LongMaker.Get(),
                                Discount = RandomGenerator.LongMaker.Get(),
                                VoucherUsageSrvs = new List<ResultVoucherUsageSrv>()
                                {
                                    new ResultVoucherUsageSrv()
                                    {
                                         Canceled = RandomGenerator.BoolMaker.Get(),
                                         ConsumDate = null,
                                         ConsumedAmount = RandomGenerator.DecimalMaker.Get(),
                                         Hash = RandomGenerator.StringMaker.Get(),
                                         UsedAmount = RandomGenerator.DecimalMaker.Get(),
                                         UserSrv = new ResultUserSrv()
                                         {
                                             Id = RandomGenerator.LongMaker.Get(),
                                             Name = RandomGenerator.StringMaker.Get(10),
                                             SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                                             SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                                             ProfileImage = RandomGenerator.StringMaker.Get()
                                         },
                                          VoucherShorterSrv = new ResultVoucherShorterSrv()
                                          {
                                               Active = RandomGenerator.BoolMaker.Get(),
                                               CreationDate = null,
                                               CreditAmount= RandomGenerator.DecimalMaker.Get(),
                                               Description = RandomGenerator.StringMaker.Get(),
                                               DiscountPercentage = RandomGenerator.LongMaker.Get(),
                                               ExpireDate = null,
                                               Hash = RandomGenerator.StringMaker.Get(),
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(),
                                               PerUserUsageLimitCount = RandomGenerator.IntegerMaker.Get(),
                                               Type = RandomGenerator.IntegerMaker.Get(),
                                               Used = RandomGenerator.BoolMaker.Get(),
                                               UsedAmount =RandomGenerator.DecimalMaker.Get()
                                          }
                                    }
                                },
                                 ProductShortSrv = new ResultProductShortSrv()
                                 {
                                          AttributeValues = new List<ResultAttributeValueSrv>()
                                          {
                                              new ResultAttributeValueSrv()
                                              {
                                                   Code = RandomGenerator.StringMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get(),
                                                   Value = RandomGenerator.StringMaker.Get()
                                              }
                                          },
                                          Business = new ResultBusinessSoftSrv()
                                          {
                                               Id = RandomGenerator.LongMaker.Get(),
                                               Name = RandomGenerator.StringMaker.Get(10),
                                               Image = RandomGenerator.StringMaker.Get(100),
                                               NumOfProducts = RandomGenerator.IntegerMaker.Get(),
                                               Rate = new ResultRateSrv
                                               {
                                                   Rate = RandomGenerator.LongMaker.Get(),
                                                   RateCount = RandomGenerator.LongMaker.Get(),
                                                   MyRate = RandomGenerator.DecimalMaker.Get()
                                               },
                                               Sheba = RandomGenerator.StringMaker.GetNumeric(10),
                                               SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                                               ImageInfo = new ResultImageInfoSrv()
                                               {
                                                   ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                                   ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                                   Height = RandomGenerator.IntegerMaker.Get(),
                                                   Width = RandomGenerator.IntegerMaker.Get(),
                                                   Description = RandomGenerator.StringMaker.Get(),
                                                   HashCode = RandomGenerator.StringMaker.Get(),
                                                   Id = RandomGenerator.LongMaker.Get(),
                                                   Name = RandomGenerator.StringMaker.Get()
                                               },
                                               Phone = RandomGenerator.StringMaker.GetNumeric(11),
                                               ServiceCallName = RandomGenerator.StringMaker.Get()
                                          },
                                          Currency = new ResultCurrencySrv()
                                          {
                                                Code = RandomGenerator.StringMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get()
                                          },
                                          Description = RandomGenerator.StringMaker.Get(),
                                          Id = RandomGenerator.LongMaker.Get(),
                                          Name = RandomGenerator.StringMaker.Get(),
                                          Price = RandomGenerator.DecimalMaker.Get(),
                                          TemplateCode = RandomGenerator.StringMaker.Get(),
                                },
                                ProductSrv = null
                            }
                },
                GuildSrv = new ResultGuildSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Code = RandomGenerator.StringMaker.Get(),
                        ImageInfo = new ResultImageInfoSrv()
                        {
                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                            Height = RandomGenerator.IntegerMaker.Get(),
                            Width = RandomGenerator.IntegerMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get()
                        },
                        Selected = RandomGenerator.BoolMaker.Get()
                    },
                    UserSrv = new ResultUserSrv() {
                    Id = RandomGenerator.LongMaker.Get(),
                    Name = RandomGenerator.StringMaker.Get(),
                    SsoId = RandomGenerator.StringMaker.Get(),
                    SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                    ProfileImage = RandomGenerator.StringMaker.Get()
                },
                CellphoneNumber = RandomGenerator.StringMaker.GetNumeric(10),
                Closed = RandomGenerator.BoolMaker.Get(),
                VerificationNeeded = RandomGenerator.BoolMaker.Get(),
                Safe = RandomGenerator.BoolMaker.Get(),
                PostVoucherEnabled = RandomGenerator.BoolMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(5),
                IssuerSrv = new ResultUserSrv() {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                        SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get()
                    },
                    WillBeBlocked = RandomGenerator.BoolMaker.Get(),
                    WillBePaid = RandomGenerator.BoolMaker.Get(),
                    UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                    Withdrawable = RandomGenerator.BoolMaker.Get(),
                    ShaparakTransactionDate = null,
                    Edited = RandomGenerator.BoolMaker.Get(),
                    Waiting = RandomGenerator.BoolMaker.Get(),
                    SubInvoice = RandomGenerator.BoolMaker.Get(),
                      AddressSrv = new ResultAddressSrv()
                      {
                            Address = RandomGenerator.StringMaker.Get(),
                            Alley = RandomGenerator.StringMaker.Get(),
                            City = RandomGenerator.StringMaker.Get(),
                            Country = RandomGenerator.StringMaker.Get(),
                            Default = RandomGenerator.BoolMaker.Get(),
                            FaxNumber = RandomGenerator.StringMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Latitude = RandomGenerator.DecimalMaker.Get(),
                            Longitude = RandomGenerator.DecimalMaker.Get(),
                            MainStreet = RandomGenerator.StringMaker.Get(),
                            PhoneNumber = RandomGenerator.StringMaker.Get(),
                            Plaque = RandomGenerator.StringMaker.Get(),
                            Postalcode = RandomGenerator.StringMaker.Get(),
                            SimpleAddress = RandomGenerator.StringMaker.Get(),
                            State = RandomGenerator.StringMaker.Get(),
                            Title = RandomGenerator.StringMaker.Get(),
                            Type = RandomGenerator.StringMaker.Get(),
                            Unit = RandomGenerator.StringMaker.Get(),
                        },
                       BankGateway = new ResultBankGatewaySrv()
                       {
                            Id = RandomGenerator.LongMaker.Get(),
                            MerchantCode= RandomGenerator.StringMaker.Get(),
                            TerminalCode = RandomGenerator.StringMaker.Get(),
                            Type = RandomGenerator.StringMaker.Get()
                       },
                        BillSettled = RandomGenerator.BoolMaker.Get(),
                         Caller = new ResultUserSrv()
                         {
                             Id = RandomGenerator.LongMaker.Get(),
                             Name = RandomGenerator.StringMaker.Get(),
                             SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                             SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                             ProfileImage = RandomGenerator.StringMaker.Get()
                         },
                          CustomerInvoice = new ResultInvoiceSrv()
                          {
                               BillNumber = RandomGenerator.StringMaker.Get(),
                                Id = RandomGenerator.LongMaker.Get(),
                                TotalAmountWithoutDiscount = RandomGenerator.LongMaker.Get(),
                                DelegationAmount = RandomGenerator.LongMaker.Get(),
                                TotalAmount = RandomGenerator.LongMaker.Get(),
                                PayableAmount = RandomGenerator.LongMaker.Get(),
                                Vat = RandomGenerator.LongMaker.Get(),
                                IssuanceDate = null,
                                DeliveryDate = null,
                                PaymentBillNumber = RandomGenerator.StringMaker.GetNumeric(5),
                                UniqueNumber = RandomGenerator.StringMaker.GetNumeric(5),
                                Description = RandomGenerator.StringMaker.Get(),
                                PaymentDate = null,
                                Payed = RandomGenerator.BoolMaker.Get(),
                                Serial = RandomGenerator.LongMaker.Get(),
                                Canceled = RandomGenerator.BoolMaker.Get(),
                                CancelDate = null
                          },
                           DepositBillId = RandomGenerator.StringMaker.Get(),
                           DepositId = RandomGenerator.StringMaker.Get(),
                           EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                           IssuancePersianDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                           LastFourDigitOfCardNumber = RandomGenerator.StringMaker.Get(),
                           MaskedCardNumber = RandomGenerator.StringMaker.Get(),
                           Metadata = RandomGenerator.StringMaker.Get(),
                           Payer = new ResultUserSrv()
                           {
                               Id = RandomGenerator.LongMaker.Get(),
                               Name = RandomGenerator.StringMaker.Get(),
                               SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                               SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                               ProfileImage = RandomGenerator.StringMaker.Get()
                           },
                           PaymentToolCode = RandomGenerator.StringMaker.Get(),
                           PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                           Rrn = RandomGenerator.StringMaker.Get(),
                           ShaparakTerminal = new ResultCmsTerminalSrv()
                           {
                                CreationDate = null,
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                TerminalNumber = RandomGenerator.LongMaker.Get()
                           },
                           SubInvoices = null,
                           TerminalNumber = RandomGenerator.LongMaker.Get(),
                           TrackerId = RandomGenerator.LongMaker.Get(),
                           TransactionReferenceId = RandomGenerator.StringMaker.Get(),
                           VerificationDate = null,
                           Wallet = RandomGenerator.StringMaker.Get(),
                           WillBePaidAt = RandomGenerator.LongMaker.Get(),
                           WillBlockedFor = RandomGenerator.LongMaker.Get()
                }
            },
                    Safe = RandomGenerator.BoolMaker.Get(),
                    PostVoucherEnabled = RandomGenerator.BoolMaker.Get(),
                    ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(5),
                    IssuerSrv = new ResultUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                        SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get()
                    },
                    WillBeBlocked = RandomGenerator.BoolMaker.Get(),
                    WillBePaid = RandomGenerator.BoolMaker.Get(),
                    UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                    Withdrawable = RandomGenerator.BoolMaker.Get(),
                    ShaparakTransactionDate = null,
                    Edited = RandomGenerator.BoolMaker.Get(),
                    Waiting = RandomGenerator.BoolMaker.Get(),
                    SubInvoice = RandomGenerator.BoolMaker.Get(),
                    TerminalNumber = RandomGenerator.LongMaker.Get(),
                    TrackerId = RandomGenerator.LongMaker.Get(),
                    TransactionReferenceId = RandomGenerator.StringMaker.Get(),
                    VerificationDate = null,
                    Wallet = RandomGenerator.StringMaker.Get(),
                    WillBePaidAt = RandomGenerator.LongMaker.Get(),
                    WillBlockedFor = RandomGenerator.LongMaker.Get(),
                    DepositBillId = RandomGenerator.StringMaker.Get(),
                    DepositId = RandomGenerator.StringMaker.Get(),
                    EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                    IssuancePersianDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    LastFourDigitOfCardNumber = RandomGenerator.StringMaker.Get(),
                    MaskedCardNumber = RandomGenerator.StringMaker.Get(),
                    Metadata = RandomGenerator.StringMaker.Get(),
                    AddressSrv = new ResultAddressSrv()
                    {
                        Address = RandomGenerator.StringMaker.Get(),
                        Alley = RandomGenerator.StringMaker.Get(),
                        City = RandomGenerator.StringMaker.Get(),
                        Country = RandomGenerator.StringMaker.Get(),
                        Default = RandomGenerator.BoolMaker.Get(),
                        FaxNumber = RandomGenerator.StringMaker.Get(),
                        Floor = RandomGenerator.StringMaker.Get(),
                        Id = RandomGenerator.LongMaker.Get(),
                        Latitude = RandomGenerator.DecimalMaker.Get(),
                        Longitude = RandomGenerator.DecimalMaker.Get(),
                        MainStreet = RandomGenerator.StringMaker.Get(),
                        PhoneNumber = RandomGenerator.StringMaker.Get(),
                        Plaque = RandomGenerator.StringMaker.Get(),
                        Postalcode = RandomGenerator.StringMaker.Get(),
                        SimpleAddress = RandomGenerator.StringMaker.Get(),
                        State = RandomGenerator.StringMaker.Get(),
                        Title = RandomGenerator.StringMaker.Get(),
                        Type = RandomGenerator.StringMaker.Get(),
                        Unit = RandomGenerator.StringMaker.Get()
                    },
                    BankGateway = new ResultBankGatewaySrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        MerchantCode = RandomGenerator.StringMaker.Get(),
                        TerminalCode = RandomGenerator.StringMaker.Get(),
                        Type = RandomGenerator.StringMaker.Get()
                    },
                    BillSettled = RandomGenerator.BoolMaker.Get(),
                    Caller = new ResultUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                        SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get()
                    },
                    Payer = new ResultUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.GetNumeric(5),
                        SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get()
                    },
                    PaymentToolCode = RandomGenerator.StringMaker.Get(),
                    PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                    Rrn = RandomGenerator.StringMaker.Get(),
                    ShaparakTerminal = new ResultCmsTerminalSrv()
                    {
                        CreationDate = null,
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        TerminalNumber = RandomGenerator.LongMaker.Get()
                    }
                },
                Message = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
