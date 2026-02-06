using System.Collections.Generic;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.ApplyVoucher.Models;
using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ErrorCode = "0",
                Message = "عملیات با موفقیت انجام شد",
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                Invoice = new ResponseInvoice()
                {
                    IssuancePersianDate = RandomGenerator.StringMaker.Get(),
                    Issuer = new ResponseUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        SsoIssuerCode = RandomGenerator.LongMaker.Get()

                    },
                    LastFourDigitOfCardNumber = RandomGenerator.StringMaker.Get(),
                    MaskedCardNumber = RandomGenerator.StringMaker.Get(),
                    Metadata = RandomGenerator.StringMaker.Get(),
                    PayableAmount = RandomGenerator.DecimalMaker.Get(),
                    Payed = RandomGenerator.BoolMaker.Get(),
                    Payer = new ResponseUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        SsoIssuerCode = RandomGenerator.LongMaker.Get()
                    },
                    PaymentBillNumber = RandomGenerator.StringMaker.Get(),
                    PaymentDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    PaymentToolCode = RandomGenerator.StringMaker.Get(),
                    PhoneNumber = RandomGenerator.StringMaker.Get(),
                    PostVoucherEnabled = RandomGenerator.BoolMaker.Get(),
                    ReferenceNumber = RandomGenerator.StringMaker.Get(),
                    Rrn = RandomGenerator.StringMaker.Get(),
                    Safe = RandomGenerator.BoolMaker.Get(),
                    Serial = RandomGenerator.LongMaker.Get(),
                    ShaparakTerminal = new ResponseCmsTerminalSrv()
                    {
                        CreationDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        TerminalNumber = RandomGenerator.LongMaker.Get(),
                    },
                    ShaparakTransactionDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    SubInvoice = RandomGenerator.BoolMaker.Get(),
                    TerminalNumber = RandomGenerator.LongMaker.Get(),
                    TotalAmount = RandomGenerator.DecimalMaker.Get(),
                    TotalAmountWithoutDiscount = RandomGenerator.DecimalMaker.Get(),
                    TrackerId = RandomGenerator.LongMaker.Get(),
                    TransactionReferenceId = RandomGenerator.StringMaker.Get(),
                    UniqueNumber = RandomGenerator.StringMaker.Get(),
                    UnsafeCloseTimeOut = RandomGenerator.LongMaker.Get(),
                    Vat = RandomGenerator.DecimalMaker.Get(),
                    Withdrawable = RandomGenerator.BoolMaker.Get(),
                    VerificationDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    VerificationNeeded = RandomGenerator.BoolMaker.Get(),
                    Waiting = RandomGenerator.BoolMaker.Get(),
                    Wallet = RandomGenerator.StringMaker.Get(),
                    WillBeBlocked = RandomGenerator.BoolMaker.Get(),
                    WillBePaid = RandomGenerator.BoolMaker.Get(),
                    WillBePaidAt = RandomGenerator.LongMaker.Get(),
                    WillBlockedFor = RandomGenerator.LongMaker.Get(),
                    WillCancelAfterTimeout = RandomGenerator.LongMaker.Get(),
                    User = new ResponseUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        SsoIssuerCode = RandomGenerator.LongMaker.Get()

                    },
                    Address = new ResponseAddressSrv()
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
                    BankGateway = new ResponseBankGatewaySrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Type = RandomGenerator.StringMaker.Get(),
                        MerchantCode = RandomGenerator.StringMaker.Get(),
                        TerminalCode = RandomGenerator.StringMaker.Get(),
                    },
                    BillNumber = RandomGenerator.StringMaker.Get(),
                    BillSettled = RandomGenerator.BoolMaker.Get(),
                    Id = RandomGenerator.LongMaker.Get(),
                    CancelDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    Canceled = RandomGenerator.BoolMaker.Get(),
                    CancelTimeoutInSeconds = RandomGenerator.LongMaker.Get(),
                    Closed = RandomGenerator.BoolMaker.Get(),
                    DeliveryDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    CellphoneNumber = RandomGenerator.StringMaker.Get(),
                    DelegationAmount = RandomGenerator.LongMaker.Get(),
                    DepositBillId = RandomGenerator.StringMaker.Get(),
                    Business = new ResponseBusiness()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        ServiceCallName = RandomGenerator.StringMaker.Get(),
                        Image = RandomGenerator.StringMaker.Get(),
                        ImageInfo = new ResponseImageInfoSrv()
                        {
                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Height = RandomGenerator.IntegerMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            Width = RandomGenerator.IntegerMaker.Get()
                        },
                        Name = RandomGenerator.StringMaker.Get(),
                        Phone = RandomGenerator.StringMaker.Get(),
                        Rate = new ResponseRate()
                        {
                            Rate = RandomGenerator.LongMaker.Get(),
                            RateCount = RandomGenerator.LongMaker.Get(),
                        },
                        Sheba = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        NumOfProducts = RandomGenerator.LongMaker.Get(),
                    },
                    DepositId = RandomGenerator.StringMaker.Get(),
                    Description = RandomGenerator.StringMaker.Get(),
                    Edited = RandomGenerator.BoolMaker.Get(),
                    EditedInvoiceId = RandomGenerator.LongMaker.Get(),
                    IssuanceDate = RandomGenerator.LongMaker.GetUniversalDateTime(),
                    Caller = new ResponseUserSrv()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        SsoIssuerCode = RandomGenerator.LongMaker.Get()
                    },
                    Guild = new ResponseGuildSrv()
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ImageInfo = new ResponseImageInfoSrv()
                        {
                            ActualHeight = RandomGenerator.IntegerMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            ActualWidth = RandomGenerator.IntegerMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Height = RandomGenerator.IntegerMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            Width = RandomGenerator.IntegerMaker.Get()

                        },
                        Selected = RandomGenerator.BoolMaker.Get(),
                    },
                    InvoiceItem = new List<ResponseInvoiceItemSrv>
                    {
                        new ResponseInvoiceItemSrv()
                        {

                        Amount = RandomGenerator.LongMaker.Get(),
                        Description=RandomGenerator.StringMaker.Get(),
                        Discount=RandomGenerator.LongMaker.Get(),
                        Id=RandomGenerator.LongMaker.Get(),
                        ProductShort = new ResponseProductShortSrv()
                        {

                            Id=RandomGenerator.LongMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get(),
                            Description=RandomGenerator.StringMaker.Get(),
                            AttributeValues = new List<ResponseAttributeValueSrv>
                            {
                                new ResponseAttributeValueSrv()
                                {
                                    Code = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Value=RandomGenerator.StringMaker.Get()
                                }

                            },
                            Business = new ResponseBusiness()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Image = RandomGenerator.StringMaker.Get(),
                                ImageInfo = new ResponseImageInfoSrv()
                                {
                                    ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                    Id = RandomGenerator.LongMaker.Get(),
                                    ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                    Description = RandomGenerator.StringMaker.Get(),
                                    HashCode = RandomGenerator.StringMaker.Get(),
                                    Height = RandomGenerator.IntegerMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Width = RandomGenerator.IntegerMaker.Get()
                                },
                                     Name = RandomGenerator.StringMaker.Get(),
                                       Phone = RandomGenerator.StringMaker.Get(),
                                       Rate = new ResponseRate()
                                       {
                                            Rate = RandomGenerator.LongMaker.Get(),
                                            RateCount = RandomGenerator.LongMaker.Get(),
                                       },
                             Sheba = RandomGenerator.StringMaker.Get(),
                             SsoId = RandomGenerator.StringMaker.Get(),
                             NumOfProducts = RandomGenerator.LongMaker.Get(),
                        },
                                                        Currency=new ResponseCurrencySrv()
                            {
                                    Code = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                            },

                          Price =RandomGenerator.DecimalMaker.Get(),
                          TemplateCode=RandomGenerator.StringMaker.Get(),


                        },
                        Product = new ResponseProductSrv()
                        {

                            AllowUserInvoice = RandomGenerator.BoolMaker.Get(),
                            EntityId= RandomGenerator.LongMaker.Get(),
                            Id= RandomGenerator.LongMaker.Get(),
                            AllowUserPrice = RandomGenerator.BoolMaker.Get(),
                            Discount=RandomGenerator.DecimalMaker.Get(),
                            RepliedItem = new ResponseItemSrv
                            {
                                Id= RandomGenerator.LongMaker.Get(),
                                Version=RandomGenerator.LongMaker.Get(),
                                TimelineId= RandomGenerator.LongMaker.Get(),
                                EntityId=RandomGenerator.LongMaker.Get(),
                                ForwardedId=RandomGenerator.LongMaker.Get(),
                                CanComment=RandomGenerator.BoolMaker.Get(),
                                CanLike=RandomGenerator.BoolMaker.Get(),
                                CanRate=RandomGenerator.BoolMaker.Get(),
                                Enable=RandomGenerator.BoolMaker.Get(),
                                Hide=RandomGenerator.BoolMaker.Get(),
                                Latitude=RandomGenerator.LongMaker.Get(),
                                LgContent=RandomGenerator.StringMaker.Get(),
                                Longitude=RandomGenerator.LongMaker.Get(),
                                Metadata=RandomGenerator.StringMaker.Get(),
                                NumOfComments=RandomGenerator.LongMaker.Get(),
                                NumOfDisLikes=RandomGenerator.LongMaker.Get(),
                                NumOfFavorites=RandomGenerator.LongMaker.Get(),
                                NumOfLikes=RandomGenerator.LongMaker.Get(),
                                NumOfShare=RandomGenerator.LongMaker.Get(),
                                ReplyPostConfirmation=RandomGenerator.BoolMaker.Get(),
                                Tags=RandomGenerator.ListMaker.GetString(),
                                UniqueId=RandomGenerator.StringMaker.Get(),
                                AttributeValues = new List<ResponseAttributeValueSrv>
                                 {
                                new ResponseAttributeValueSrv()
                                {
                                    Code = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Value=RandomGenerator.StringMaker.Get()
                                }

                                },
                                Rate = new ResponseRate()
                                       {
                                            Rate = RandomGenerator.LongMaker.Get(),
                                            RateCount = RandomGenerator.LongMaker.Get(),
                                       },
                                 User=new ResponseUserSrv()
                                 {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    ProfileImage = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.StringMaker.Get(),
                                    SsoIssuerCode = RandomGenerator.LongMaker.Get()

                                 },
                                 Timestamp=RandomGenerator.LongMaker.Get(),
                                 TemplateCode=RandomGenerator.StringMaker.Get(),
                                    UserPostInfo=new ResponseUserPostInfoSrv()
                               {
                                 Disliked=RandomGenerator.BoolMaker.Get(),
                                 Favorite=RandomGenerator.BoolMaker.Get(),
                                 Liked=RandomGenerator.BoolMaker.Get(),
                                 PostId=RandomGenerator.LongMaker.Get(),
                               },
                                    TagsTrees = new List<ResponseTagTreeSoftSrv>()
                                    {
                                        new ResponseTagTreeSoftSrv()
                                        {
                                            Code=RandomGenerator.StringMaker.Get(),
                                            Id=RandomGenerator.LongMaker.Get(),
                                            Name=RandomGenerator.StringMaker.Get()
                                        }
                                    },
                                Business = new ResponseBusiness()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Image = RandomGenerator.StringMaker.Get(),
                                ImageInfo = new ResponseImageInfoSrv()
                                {
                                    ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                    Id = RandomGenerator.LongMaker.Get(),
                                    ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                    Description = RandomGenerator.StringMaker.Get(),
                                    HashCode = RandomGenerator.StringMaker.Get(),
                                    Height = RandomGenerator.IntegerMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Width = RandomGenerator.IntegerMaker.Get()
                                },
                                     Name = RandomGenerator.StringMaker.Get(),
                                       Phone = RandomGenerator.StringMaker.Get(),
                                       Rate = new ResponseRate()
                                       {
                                            Rate = RandomGenerator.LongMaker.Get(),
                                            RateCount = RandomGenerator.LongMaker.Get(),
                                       },
                             Sheba = RandomGenerator.StringMaker.Get(),
                             SsoId = RandomGenerator.StringMaker.Get(),
                             NumOfProducts = RandomGenerator.LongMaker.Get(),
                        },


                            },
                            AttributeValues = new List<ResponseAttributeValueSrv>
                            {
                                new ResponseAttributeValueSrv()
                                {
                                    Code = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Value=RandomGenerator.StringMaker.Get()
                                }

                            },
                            AvailableCount=RandomGenerator.DecimalMaker.Get(),
                            CanComment=RandomGenerator.BoolMaker.Get(),
                            CanLike =RandomGenerator.BoolMaker.Get(),
                            CanRate=RandomGenerator.BoolMaker.Get(),
                            Business = new ResponseBusiness()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Image = RandomGenerator.StringMaker.Get(),
                                ImageInfo = new ResponseImageInfoSrv()
                                {
                                    ActualHeight = RandomGenerator.IntegerMaker.Get(),
                                    Id = RandomGenerator.LongMaker.Get(),
                                    ActualWidth = RandomGenerator.IntegerMaker.Get(),
                                    Description = RandomGenerator.StringMaker.Get(),
                                    HashCode = RandomGenerator.StringMaker.Get(),
                                    Height = RandomGenerator.IntegerMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Width = RandomGenerator.IntegerMaker.Get()
                                },
                                     Name = RandomGenerator.StringMaker.Get(),
                                       Phone = RandomGenerator.StringMaker.Get(),
                                       Rate = new ResponseRate()
                                       {
                                            Rate = RandomGenerator.LongMaker.Get(),
                                            RateCount = RandomGenerator.LongMaker.Get(),
                                       },
                             Sheba = RandomGenerator.StringMaker.Get(),
                             SsoId = RandomGenerator.StringMaker.Get(),
                             NumOfProducts = RandomGenerator.LongMaker.Get(),
                        },
                            Description = RandomGenerator.StringMaker.Get(),
                            Preview=RandomGenerator.StringMaker.Get(),
                            CategoryList = RandomGenerator.ListMaker.GetString(1),
                            Rate= new ResponseRate()
                            {
                                Rate = RandomGenerator.LongMaker.Get(),
                                RateCount = RandomGenerator.LongMaker.Get(),
                            },
                            Content = RandomGenerator.StringMaker.Get(),
                            Currency=new ResponseCurrencySrv()
                            {
                                    Code = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                            },
                            Enable=RandomGenerator.BoolMaker.Get(),
                            ForwardedId=RandomGenerator.LongMaker.Get(),
                            Guild=new ResponseGuildSrv()
                            {
                                    Code = RandomGenerator.StringMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Id = RandomGenerator.LongMaker.Get(),
                            },
                            Hide=RandomGenerator.BoolMaker.Get(),
                            Latitude=RandomGenerator.LongMaker.Get(),
                            LgContent=RandomGenerator.StringMaker.Get(),
                            Longitude=RandomGenerator.LongMaker.Get(),
                            Metadata=RandomGenerator.StringMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get(),
                            NumOfComments=RandomGenerator.LongMaker.Get(),
                            NumOfDisLikes=RandomGenerator.LongMaker.Get(),
                            NumOfFavorites=RandomGenerator.LongMaker.Get(),
                            NumOfLikes=RandomGenerator.LongMaker.Get(),
                            NumOfShare=RandomGenerator.LongMaker.Get(),
                            PreferredTaxRate=RandomGenerator.LongMaker.Get(),
                            PreviewInfo=new ResponseImageInfoSrv()
                            {
                                    Name = RandomGenerator.StringMaker.Get(),
                                    Id = RandomGenerator.LongMaker.Get(),
                                    ActualHeight=RandomGenerator.IntegerMaker.Get(),
                                    ActualWidth=RandomGenerator.IntegerMaker.Get(),
                                    Description=RandomGenerator.StringMaker.Get(),
                                    HashCode=RandomGenerator.StringMaker.Get(),
                                    Height=RandomGenerator.IntegerMaker.Get(),
                                    Width=RandomGenerator.IntegerMaker.Get(),
                            },
                            Price=RandomGenerator.DecimalMaker.Get(),
                            RelatedProductsId=RandomGenerator.LongMaker.Get(),
                            ReplyPostConfirmation=RandomGenerator.BoolMaker.Get(),
                            ProductGroup=new ResponseProductGroupSrv()
                            {
                                Id=RandomGenerator.LongMaker.Get(),
                                SharedAttributeCodes=RandomGenerator.ListMaker.GetString(1),
                            },
                             SaleInfo=new ResponseSaleInfo()
                             {
                                 Id = RandomGenerator.LongMaker.Get(),
                                 DiscountPercent=RandomGenerator.LongMaker.Get(),
                                 EndDate=RandomGenerator.LongMaker.GetUniversalDateTime(),
                                 StartDate=RandomGenerator.LongMaker.GetUniversalDateTime(),
                                 Type=RandomGenerator.StringMaker.Get(),
                             },

                             SubProducts=new List<ResponseSubProductSrv>
                             {
                                 new ResponseSubProductSrv()
                                 {
                                    AttributeValues= new List<ResponseAttributeValueSrv>
                                    {
                                      new ResponseAttributeValueSrv()
                                      {
                                          Code=RandomGenerator.StringMaker.Get(),
                                          Name=RandomGenerator.StringMaker.Get(),
                                          Value=RandomGenerator.StringMaker.Get(),

                                      }
                                    },
                                    AvailableCount=RandomGenerator.LongMaker.Get(),
                                    Discount = RandomGenerator.LongMaker.Get(),
                                    Id=RandomGenerator.LongMaker.Get(),
                                    PreviewInfo = new ResponseImageInfoSrv()
                                    {
                                        Name = RandomGenerator.StringMaker.Get(),
                                        Id = RandomGenerator.LongMaker.Get(),
                                        ActualHeight=RandomGenerator.IntegerMaker.Get(),
                                        ActualWidth=RandomGenerator.IntegerMaker.Get(),
                                        Description=RandomGenerator.StringMaker.Get(),
                                        HashCode=RandomGenerator.StringMaker.Get(),
                                        Height=RandomGenerator.IntegerMaker.Get(),
                                        Width=RandomGenerator.IntegerMaker.Get(),

                                    },
                                    Price = RandomGenerator.LongMaker.Get(),

                                 }

                             },
                             Tags = RandomGenerator.ListMaker.GetString(1),
                             TagTrees = new List<ResponseTagTreeSoftSrv>
                             {
                                 new ResponseTagTreeSoftSrv()
                                 {
                                     Id=RandomGenerator.LongMaker.Get(),
                                     Name=RandomGenerator.StringMaker.Get(),
                                     Code=RandomGenerator.StringMaker.Get(),
                                 }
                             },
                             TemplateCode=RandomGenerator.StringMaker.Get(),
                             TimelineId=RandomGenerator.LongMaker.Get(),
                             Timestamp=RandomGenerator.LongMaker.Get(),
                             UniqueId=RandomGenerator.StringMaker.Get(),
                             Unlimited = RandomGenerator.BoolMaker.Get(),
                             UserPostInfo=new ResponseUserPostInfoSrv()
                             {
                                 Disliked=RandomGenerator.BoolMaker.Get(),
                                 Favorite=RandomGenerator.BoolMaker.Get(),
                                 Liked=RandomGenerator.BoolMaker.Get(),
                                 PostId=RandomGenerator.LongMaker.Get(),
                             },
                             User=new ResponseUserSrv()
                             {
                                    Id = RandomGenerator.LongMaker.Get(),
                                    Name = RandomGenerator.StringMaker.Get(),
                                    ProfileImage = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.StringMaker.Get(),
                                    SsoIssuerCode = RandomGenerator.LongMaker.Get()

                             },
                             Version = RandomGenerator.IntegerMaker.Get()
                        },
                        Quantity=RandomGenerator.LongMaker.Get(),
                        VoucherUsageSrvs=new List<ResponseVoucherUsageSrv>
                        {
                            new ResponseVoucherUsageSrv()
                            {
                                Canceled=RandomGenerator.BoolMaker.Get(),
                                ConsumDate=RandomGenerator.LongMaker.GetUniversalDateTime(),
                                ConsumedAmount=RandomGenerator.LongMaker.Get(),
                                Hash=RandomGenerator.StringMaker.Get(),
                                UsedAmount=RandomGenerator.LongMaker.Get(),
                                VoucherShorter=new ResponseVoucherShorterSrv()
                                {
                                    Active=RandomGenerator.BoolMaker.Get(),
                                    CreationDate=RandomGenerator.LongMaker.GetUniversalDateTime(),
                                    UsedAmount=RandomGenerator.LongMaker.Get(),
                                    Hash=RandomGenerator.StringMaker.Get(),
                                    CreditAmount=RandomGenerator.LongMaker.Get(),
                                    Description =RandomGenerator.StringMaker.Get(),
                                    DiscountPercentage=RandomGenerator.LongMaker.Get(),
                                    ExpireDate=RandomGenerator.LongMaker.GetUniversalDateTime(),
                                    Id=RandomGenerator.LongMaker.Get(),
                                    Name=RandomGenerator.StringMaker.Get(),
                                    Type=RandomGenerator.LongMaker.Get(),
                                    Used=RandomGenerator.BoolMaker.Get(),
                                    PerUserUsageLimitCount = RandomGenerator.LongMaker.Get(),
                                }
                            }
                        }
                        }
                    },
                }
            };
        }
    }
}
