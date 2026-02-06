using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels;

namespace Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.ResponseModelBuilders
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

        #region Private Region

        private static Response BuildSuccessModel()
        {
            return new Response()
            {

                Count = RandomGenerator.IntegerMaker.Get(10,30),
                ErrorCode = 0,
                HasError = false,
                Message = string.Empty,
                MessageId = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),

                Result = new List<InvoiceSrv>
                {
                    new InvoiceSrv
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        TotalAmountWithoutDiscount = RandomGenerator.DecimalMaker.Get(),
                        DelegationAmount = RandomGenerator.DecimalMaker.Get(),
                        TotalAmount = RandomGenerator.DecimalMaker.Get(),
                        PayableAmount = RandomGenerator.DecimalMaker.Get(),
                        Vat = RandomGenerator.DecimalMaker.Get(),
                        IssuanceDate = null,
                        DeliveryDate = 0,
                        BillNumber = RandomGenerator.StringMaker.GetGuid(),
                        PaymentBillNumber = RandomGenerator.StringMaker.GetNumeric(8),
                        UniqueNumber = RandomGenerator.StringMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        PaymentDate = 0,
                        Payed = Faker.Boolean.Random(),
                        Serial = RandomGenerator.LongMaker.Get(),
                        Canceled = Faker.Boolean.Random(),
                        CancelDate = 0,
                        Business = GetBusinessSoftSrv(),
                        InvoiceItemSrvs = new List<InvoiceItemSrv>
                        {
                            GetInvoiceItemSrv()
                        },
                        UserSrv = GetUserSrv(),
                        GuildSrv = GetGuildSrv(),
                        AddressSrv = GetAddressSrv(),
                        BankGateway = GetBankGateway(),
                        BillSettled = Faker.Boolean.Random(),
                        Caller = GetUserSrv(),
                        CellphoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                        Closed = Faker.Boolean.Random(),
                        CustomerInvoice = new InvoiceSrv(),
                        DepositBillId = RandomGenerator.StringMaker.GetNumeric(25),
                        DepositId = RandomGenerator.StringMaker.GetNumeric(25),
                        Edited = Faker.Boolean.Random(),
                        EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                        IssuancePersianDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd hh:mm:ss"),
                        IssuerSrv = GetUserSrv(),
                        LastFourDigitOfCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                        MaskedCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                        Payer = GetUserSrv(),
                        PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                        PostVoucherEnabled = Faker.Boolean.Random(),
                        Rrn = RandomGenerator.StringMaker.Get(),
                        Safe = Faker.Boolean.Random(),
                        ShaparakTerminal = new CmsTerminalSrv(),
                        ShaparakTransactionDate = null,
                        SubInvoice = Faker.Boolean.Random(),
                        SubInvoices = new List<InvoiceSrv>(),
                        TerminalNumber = RandomGenerator.LongMaker.Get(),
                        WillBeBlocked = Faker.Boolean.Random(),
                        WillBePaid = Faker.Boolean.Random(),
                        UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                        Withdrawable = Faker.Boolean.Random(),
                        Waiting = false
                    }
                },
                Aggregations = GetAggregations()
            };
        }
        private static Aggregations GetAggregations()
        {
            return new Aggregations
            {
                DelegationAmountSum = RandomGenerator.DecimalMaker.Get(),
                PayableAmountSum = RandomGenerator.DecimalMaker.Get(),
                TotalAmountSum = RandomGenerator.DecimalMaker.Get(),
            };
        }
        private static BankGatewaySrv GetBankGateway()
        {
            return new BankGatewaySrv
            {
                Type = RandomGenerator.StringMaker.Get(),
                Id = RandomGenerator.LongMaker.Get(),
                MerchantCode = RandomGenerator.StringMaker.GetNumeric(7),
                TerminalCode = RandomGenerator.StringMaker.GetNumeric(7),
            };
        }

        private static AddressSrv GetAddressSrv()
        {
            return new AddressSrv
            {
                Address = RandomGenerator.StringMaker.Get(),
                Alley = RandomGenerator.StringMaker.Get(),
                City = RandomGenerator.StringMaker.Get(),
                Country = RandomGenerator.StringMaker.Get(),
                Default = Faker.Boolean.Random(),
                FaxNumber = RandomGenerator.StringMaker.GetNumeric(11),
                Floor = RandomGenerator.StringMaker.GetNumeric(1),
                Id = RandomGenerator.LongMaker.Get(),
                Latitude = RandomGenerator.DecimalMaker.Get(),
                Longitude = RandomGenerator.DecimalMaker.Get(),
                MainStreet = RandomGenerator.StringMaker.Get(),
                PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                Plaque = RandomGenerator.StringMaker.GetNumeric(1),
                Postalcode = RandomGenerator.StringMaker.GetNumeric(10),
                SimpleAddress = RandomGenerator.StringMaker.Get(),
                State = RandomGenerator.StringMaker.Get(),
                Title = RandomGenerator.StringMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
                Unit = RandomGenerator.StringMaker.GetNumeric(2),
            };
        }

        private static InvoiceItemSrv GetInvoiceItemSrv()
        {
            return new InvoiceItemSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                ProductShortSrv = GetProductShortSrv(),
                Amount = RandomGenerator.DecimalMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                Discount = RandomGenerator.DecimalMaker.Get(),
                Quantity = RandomGenerator.DecimalMaker.Get(),
                VoucherUsageSrvs = new List<VoucherUsageSrv>(),
                ProductSrv = GetProductSrv(),
            };
        }

        private static ProductShortSrv GetProductShortSrv()
        {
            var attributeSrvList = new List<AttributeValueSrv>();
            for (int i = 0; i < 3; i++)
            {
                attributeSrvList.Add(GetAttributeValueSrv());
            }

            return new ProductShortSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Price = RandomGenerator.DecimalMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                AttributeValues = attributeSrvList,
                TemplateCode = RandomGenerator.StringMaker.Get(),
                Currency = GetCurrencySrv(),
                Business = GetBusinessSoftSrv(),
            };
        }

        private static CurrencySrv GetCurrencySrv()
        {
            return new CurrencySrv
            {
                Code = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
            };
        }

        private static AttributeValueSrv GetAttributeValueSrv()
        {
            return new AttributeValueSrv
            {
                Code = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Value = RandomGenerator.StringMaker.Get()
            };
        }


        private static BusinessSoftSrv GetBusinessSoftSrv()
        {
            return new BusinessSoftSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Image = RandomGenerator.StringMaker.Get(),
                NumOfProducts = RandomGenerator.LongMaker.Get(),
                Rate = GetRateSrv(),
                Sheba = RandomGenerator.StringMaker.GetNumeric(24),
                SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                ImageInfo = GetImageInfo(),
                ServiceCallName = RandomGenerator.StringMaker.Get(),
            };
        }

        private static RateSrv GetRateSrv()
        {
            return new RateSrv
            {
                Rate = RandomGenerator.LongMaker.Get(),
                RateCount = RandomGenerator.LongMaker.Get()
            };
        }

        private static GuildSrv GetGuildSrv()
        {
            return new GuildSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Code = RandomGenerator.StringMaker.Get(),
                ImageInfo = GetImageInfo(),
                Selected = Faker.Boolean.Random()
            };
        }

        private static ImageInfoSrv GetImageInfo()
        {
            return new ImageInfoSrv
            {
                ActualHeight = RandomGenerator.LongMaker.Get(),
                ActualWidth = RandomGenerator.LongMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                HashCode = RandomGenerator.StringMaker.Get(),
                Height = RandomGenerator.LongMaker.Get(),
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Width = RandomGenerator.LongMaker.Get()
            };
        }
        private static UserSrv GetUserSrv()
        {
            return new UserSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                ProfileImage = RandomGenerator.StringMaker.Get(),
                SsoId = RandomGenerator.StringMaker.GetNumeric(4),
                SsoIssuerCode = RandomGenerator.LongMaker.Get()
            };
        }
        private static ProductSrv GetProductSrv()
        {
            var attributeSrvList = new List<AttributeValueSrv>();
            for (int i = 0; i < 3; i++)
            {
                attributeSrvList.Add(GetAttributeValueSrv());
            }
            return new ProductSrv
            {
                AllowUserInvoice = Faker.Boolean.Random(),
                AllowUserPrice = Faker.Boolean.Random(),
                AttributeValues = attributeSrvList,
                AvailableCount = RandomGenerator.LongMaker.Get(),
                Business = GetBusinessSoftSrv(),
                CanComment = Faker.Boolean.Random(),
                CanLike = Faker.Boolean.Random(),
                CanRate = Faker.Boolean.Random(),
                CategoryList = RandomGenerator.ListMaker.GetString(3),
                Content = RandomGenerator.StringMaker.Get(),
                Currency = GetCurrencySrv(),
                Description = RandomGenerator.StringMaker.Get(),
                Discount = RandomGenerator.DecimalMaker.Get(),
                Enable = Faker.Boolean.Random(),
                EntityId = RandomGenerator.LongMaker.Get(),
                ForwardedId = RandomGenerator.LongMaker.Get(),
                Guild = GetGuildSrv(),
                Hide = Faker.Boolean.Random(),
                Id = RandomGenerator.LongMaker.Get(),
                Latitude = RandomGenerator.LongMaker.Get(),
                Longitude = RandomGenerator.LongMaker.Get(),
                LgContent = RandomGenerator.StringMaker.Get(),
                Metadata = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                NumOfComments = RandomGenerator.LongMaker.Get(),
                NumOfDisLikes = RandomGenerator.LongMaker.Get(),
                NumOfFavorites = RandomGenerator.LongMaker.Get(),
                NumOfLikes = RandomGenerator.LongMaker.Get(),
                NumOfShare = RandomGenerator.LongMaker.Get(),
                ParentProduct = GetProductShortSrv(),
                PreferredTaxRate = RandomGenerator.LongMaker.Get(),
                Preview = RandomGenerator.StringMaker.Get(),
                PreviewInfo = GetImageInfo(),
                ProductGroup = GetProductGroup(),
                Rate = GetRateSrv(),
                RelatedProductsId = new List<long>
                {
                    RandomGenerator.LongMaker.Get(),
                    RandomGenerator.LongMaker.Get(),
                },
                RepliedItemSrv = GetItemSrv(),
                ReplyPostConfirmation = Faker.Boolean.Random(),
                SaleInfo = GetSaleInfo(),
                SubProducts = GetSubProducts(),
                Tags = RandomGenerator.ListMaker.GetString(3),
                TagTrees = GetTagTree(),
                TemplateCode = RandomGenerator.StringMaker.Get(),
                TimelineId = RandomGenerator.LongMaker.Get(),
                Timestamp = RandomGenerator.LongMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.GetNumeric(15),
                Unlimited = Faker.Boolean.Random(),
                UserPostInfo = GetUserPostInfo(),
                UserSrv = GetUserSrv(),
                Version = RandomGenerator.LongMaker.Get()

            };
        }

        private static ProductGroupSrv GetProductGroup()
        {
            return new ProductGroupSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                SharedAttributeCodes = RandomGenerator.ListMaker.GetString(3),
            };
        }

        private static ItemSrv GetItemSrv()
        {
            var attributeSrvList = new List<AttributeValueSrv>();
            for (int i = 0; i < 3; i++)
            {
                attributeSrvList.Add(GetAttributeValueSrv());
            }
            return new ItemSrv
            {
                Id = RandomGenerator.LongMaker.Get(),
                Latitude = RandomGenerator.LongMaker.Get(),
                Longitude = RandomGenerator.LongMaker.Get(),
                LgContent = RandomGenerator.StringMaker.Get(),
                Metadata = RandomGenerator.StringMaker.Get(),
                AttributeValues = attributeSrvList,
                Business = GetBusinessSoftSrv(),
                NumOfComments = RandomGenerator.LongMaker.Get(),
                NumOfDisLikes = RandomGenerator.LongMaker.Get(),
                NumOfFavorites = RandomGenerator.LongMaker.Get(),
                NumOfLikes = RandomGenerator.LongMaker.Get(),
                NumOfShare = RandomGenerator.LongMaker.Get(),
                CanComment = Faker.Boolean.Random(),
                CanLike = Faker.Boolean.Random(),
                CanRate = Faker.Boolean.Random(),
                Enable = Faker.Boolean.Random(),
                EntityId = RandomGenerator.LongMaker.Get(),
                ForwardedId = RandomGenerator.LongMaker.Get(),
                Hide = Faker.Boolean.Random(),
                Rate = GetRateSrv(),
                ReplyPostConfirmation = Faker.Boolean.Random(),
                Tags = RandomGenerator.ListMaker.GetString(3),
                TagTrees = GetTagTree(),
                TemplateCode = RandomGenerator.StringMaker.Get(),
                TimelineId = RandomGenerator.LongMaker.Get(),
                Timestamp = RandomGenerator.LongMaker.Get(),
                UniqueId = RandomGenerator.StringMaker.GetNumeric(15),
                UserPostInfo = GetUserPostInfo(),
                UserSrv = GetUserSrv(),
                Version = RandomGenerator.LongMaker.Get(),
                RepliedItemSrv = new ItemSrv(),

            };
        }

        private static SaleInfo GetSaleInfo()
        {
            return new SaleInfo
            {
                DiscountPercent = RandomGenerator.DecimalMaker.Get(),
                Id = RandomGenerator.LongMaker.Get(),
                EndDate = 0,
                StartDate = 0,
                Type = RandomGenerator.StringMaker.GetNumeric(1)
            };
        }

        private static List<SubProductSrv> GetSubProducts()
        {
            return new List<SubProductSrv>
            {
                new SubProductSrv
                {
                    AttributeValues=GetAttributeValueSrv(),
                    AvailableCount=RandomGenerator.LongMaker.Get(),
                    Discount=RandomGenerator.DecimalMaker.Get(),
                    Id=RandomGenerator.LongMaker.Get(),
                    PreviewInfo=GetImageInfo(),
                    Price=RandomGenerator.LongMaker.Get()

                }
            };
        }

        private static List<TagTreeSoftSrv> GetTagTree()
        {
            return new List<TagTreeSoftSrv>
            {
                new TagTreeSoftSrv
                {
                    Code=RandomGenerator.StringMaker.GetNumeric(5),
                    Id=RandomGenerator.LongMaker.Get(),
                    Name=RandomGenerator.StringMaker.Get()
                }
            };
        }

        private static UserPostInfoSrv GetUserPostInfo()
        {
            return new UserPostInfoSrv
            {
                Disliked = Faker.Boolean.Random(),
                Favorite = Faker.Boolean.Random(),
                Liked = Faker.Boolean.Random(),
                PostId = RandomGenerator.LongMaker.Get()
            };
        }

        #endregion
    }
}
