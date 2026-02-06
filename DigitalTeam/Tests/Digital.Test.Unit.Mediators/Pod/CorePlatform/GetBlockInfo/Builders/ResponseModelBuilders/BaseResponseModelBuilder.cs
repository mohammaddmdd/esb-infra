using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response ValidModelNotFound { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidModelNotFound = BuildValidModelNotFound();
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

        public static TheoryData<InputTest> SuccessModelNotFound
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RecordNotFoundGeneral.ToSafeInt() },ValidModelNotFound.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                Result = new List<ResponseBlockInfoSrv>
                {
                    new ResponseBlockInfoSrv
                    {
                        Amount=RandomGenerator.LongMaker.Get(),
                        BlockEndDate=RandomGenerator.LongMaker.Get(),
                        BlockedUser=new ResponseBlockedUser()
                        {
                            Id=RandomGenerator.LongMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get(),
                            ProfileImage=RandomGenerator.StringMaker.Get(),
                            SsoId=RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode=RandomGenerator.LongMaker.Get(),
                        },
                        BranchCode=RandomGenerator.DecimalMaker.Get(),
                        CauseType=RandomGenerator.StringMaker.Get(),
                        CreationDate=RandomGenerator.LongMaker.Get(),
                        Currency= new ResponseCurrency()
                        {
                            Code=RandomGenerator.StringMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get()
                        },
                        Description=RandomGenerator.StringMaker.Get(),
                        Id=RandomGenerator.LongMaker.Get(),
                        Issuer=new ReponseIssuer()
                        {
                            Id=RandomGenerator.LongMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get(),
                            ProfileImage=RandomGenerator.StringMaker.Get(),
                            SsoId=RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode=RandomGenerator.LongMaker.Get(),
                        },
                        LetterInfo= new ResponseLetterInfo()
                        {
                            Cause=RandomGenerator.StringMaker.Get(),
                            Description=RandomGenerator.StringMaker.Get(),
                            FileAddress=RandomGenerator.StringMaker.Get(),
                            Id=RandomGenerator.LongMaker.Get(),
                            LetterDate=RandomGenerator.LongMaker.Get(),
                            Organization=RandomGenerator.StringMaker.Get(),
                            Number=RandomGenerator.StringMaker.Get(),
                            ReceiptDate=RandomGenerator.LongMaker.Get(),
                            Title=RandomGenerator.StringMaker.Get()
                        },
                        SrcGuild=new ResponseSrcGuild()
                        {
                            Code=RandomGenerator.StringMaker.Get(),
                            Id=RandomGenerator.LongMaker.Get(),
                            ImageInfo=new ResponseImageInfo()
                            {
                                Id=RandomGenerator.LongMaker.Get(),
                                Name=RandomGenerator.StringMaker.Get(),
                                ActualHeight=RandomGenerator.LongMaker.Get(),
                                ActualWidth=RandomGenerator.LongMaker.Get(),
                                Description=RandomGenerator.StringMaker.Get(),
                                HashCode=RandomGenerator.StringMaker.Get(),
                                Height=RandomGenerator.LongMaker.Get(),
                                Width=RandomGenerator.LongMaker.Get(),
                            },
                            Name=RandomGenerator.StringMaker.Get(),
                            Selected=RandomGenerator.BoolMaker.Get(),
                        },
                        SrcWallet=RandomGenerator.StringMaker.Get(),
                        Status=RandomGenerator.StringMaker.Get(),
                        Type=RandomGenerator.StringMaker.Get(),
                        UnblockAmount=RandomGenerator.DecimalMaker.Get(),
                        UniqueId=RandomGenerator.StringMaker.Get(),
                        WillBeBlockAmount=RandomGenerator.DecimalMaker.Get(),
                        Wallet=new ResponseWallet()
                        {
                            Code=RandomGenerator.StringMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get()
                        },
                        UnblockInfoSrvList= new List<ResponseUnblockInfo>
                        {
                            new ResponseUnblockInfo()
                            {

                                CreationDate=RandomGenerator.LongMaker.Get(),
                                Description=RandomGenerator.StringMaker.Get(),
                                Id=RandomGenerator.LongMaker.Get(),
                                Issuer=new ReponseIssuer()
                                {
                                    Id=RandomGenerator.LongMaker.Get(),
                                    Name=RandomGenerator.StringMaker.Get(),
                                    ProfileImage=RandomGenerator.StringMaker.Get(),
                                    SsoId=RandomGenerator.StringMaker.Get(),
                                    SsoIssuerCode=RandomGenerator.LongMaker.Get(),
                                },
                                UnblockInfoLetterSrv=new ResponseUnblockInfoLetterSrv()
                                {
                                    Cause=RandomGenerator.StringMaker.Get(),
                                    Description=RandomGenerator.StringMaker.Get(),
                                    FileAddress=RandomGenerator.StringMaker.Get(),
                                    Id=RandomGenerator.LongMaker.Get(),
                                    LetterDate=RandomGenerator.LongMaker.Get(),
                                    Organization=RandomGenerator.StringMaker.Get(),
                                    Number=RandomGenerator.StringMaker.Get(),
                                    ReceiptDate=RandomGenerator.LongMaker.Get(),
                                    Title=RandomGenerator.StringMaker.Get(),
                                }
                            }
                        }
                    }
                }
            };
        }

        private static Response BuildValidModelNotFound()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                Result = new List<ResponseBlockInfoSrv> { }
            };
        }

        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(0),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                Result = new List<ResponseBlockInfoSrv>
                {
                    new ResponseBlockInfoSrv
                    {
                        Amount = null,
                        BlockEndDate = null,
                        BlockedUser = new ResponseBlockedUser()
                        {
                            Id = null,
                            Name = null,
                            ProfileImage = null,
                            SsoId = null,
                            SsoIssuerCode = null,
                        },
                        BranchCode = null,
                        CauseType = null,
                        CreationDate = null,
                        Currency = new ResponseCurrency()
                        {
                            Code = null,
                            Name = null,
                        },
                        Description = null,
                        Id = null,
                        Issuer = new ReponseIssuer()
                        {
                            Id = null,
                            Name = null,
                            ProfileImage = null,
                            SsoId = null,
                            SsoIssuerCode = null,
                        },
                        LetterInfo = new ResponseLetterInfo()
                        {
                            Cause = null,
                            Description = null,
                            FileAddress = null,
                            Id = null,
                            LetterDate = null,
                            Organization = null,
                            Number = null,
                            ReceiptDate = null,
                            Title = null,
                        },
                        SrcGuild = new ResponseSrcGuild()
                        {
                            Code = null,
                            Id = null,
                            ImageInfo = new ResponseImageInfo()
                            {
                                Id = null,
                                Name = null,
                                ActualHeight = null,
                                ActualWidth = null,
                                Description = null,
                                HashCode = null,
                                Height = null,
                                Width = null,
                            },
                            Name = null,
                            Selected = null,
                        },
                        SrcWallet = null,
                        Status = null,
                        Type = null,
                        UnblockAmount = null,
                        UniqueId = null,
                        WillBeBlockAmount = null,
                        Wallet = new ResponseWallet()
                        {
                            Code = null,
                            Name = null,
                        },
                        UnblockInfoSrvList = new List<ResponseUnblockInfo>
                        {
                            new ResponseUnblockInfo()
                            {

                                CreationDate = null,
                                Description = null,
                                Id = null,
                                Issuer = new ReponseIssuer()
                                {
                                    Id = null,
                                    Name = null,
                                    ProfileImage = null,
                                    SsoId = null,
                                    SsoIssuerCode = null,
                                },
                                UnblockInfoLetterSrv = new ResponseUnblockInfoLetterSrv()
                                {
                                    Cause = null,
                                    Description = null,
                                    FileAddress = null,
                                    Id = null,
                                    LetterDate = null,
                                    Organization = null,
                                    Number = null,
                                    ReceiptDate = null,
                                    Title = null
                                }
                            }
                        }
                    }
                }
            };
        }
    }
}
