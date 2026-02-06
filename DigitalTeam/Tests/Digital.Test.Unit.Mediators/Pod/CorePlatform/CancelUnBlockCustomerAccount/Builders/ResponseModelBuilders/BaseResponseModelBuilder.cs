using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidSuccessfulModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidSuccessfulModel = BuildSuccessfulModel();
        }

        private static Response BuildSuccessfulModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(0),
                Count = 0,
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseBlockInfo
                {
                    Amount = RandomGenerator.DecimalMaker.Get(),
                    UniqueId = RandomGenerator.StringMaker.Get(),
                    BlockedUser = new ResponseBlockedUser()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                    },
                    CauseType = RandomGenerator.StringMaker.Get(),
                    BranchCode = RandomGenerator.LongMaker.Get(),
                    BlockEndDate = RandomGenerator.LongMaker.Get(),
                    CreationDate = RandomGenerator.LongMaker.Get(),
                    Description = RandomGenerator.StringMaker.Get(),
                    Currency = new ResponseCurrency()
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get()
                    },
                    Id = RandomGenerator.LongMaker.Get(),
                    Issuer = new ResponseBlockedUser()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        ProfileImage = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                    },
                    LetterInfo = new ResponseLetterInfo()
                    {
                        Cause = RandomGenerator.StringMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        FileAddress = RandomGenerator.StringMaker.Get(),
                        Id = RandomGenerator.LongMaker.Get(),
                        LetterDate = RandomGenerator.LongMaker.Get(),
                        Organization = RandomGenerator.StringMaker.Get(),
                        Number = RandomGenerator.StringMaker.Get(),
                        ReceiptDate = RandomGenerator.LongMaker.Get(),
                        Title = RandomGenerator.StringMaker.Get()
                    },
                    SrcWallet = RandomGenerator.StringMaker.Get(),
                    Status = RandomGenerator.StringMaker.Get(),
                    Type = RandomGenerator.StringMaker.Get(),
                    UnblockAmount = RandomGenerator.LongMaker.Get(),
                    Wallet = new ResponseWallet()
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get()
                    },
                    WillBeBlockAmount = RandomGenerator.LongMaker.Get(),
                    UnblockInfoSrvList = new List<ResponseUnblockInfoSrvList>
                    {
                        new ResponseUnblockInfoSrvList()
                        {
                            CreationDate = RandomGenerator.LongMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Issuer = new ResponseBlockedUser()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                ProfileImage = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.StringMaker.Get(),
                                SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                            },
                            UnblockInfoLetterSrv = new ResponseUnblockInfoLetter()
                            {
                                Cause = RandomGenerator.StringMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                FileAddress = RandomGenerator.StringMaker.Get(),
                                Id = RandomGenerator.LongMaker.Get(),
                                LetterDate = RandomGenerator.LongMaker.Get(),
                                Organization = RandomGenerator.StringMaker.Get(),
                                Number = RandomGenerator.StringMaker.Get(),
                                ReceiptDate = RandomGenerator.LongMaker.Get(),
                                Title = RandomGenerator.StringMaker.Get(),
                            },
                        }
                    },
                    SrcGuild = new ResponseSrcGuild()
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Id = RandomGenerator.LongMaker.Get(),
                        ImageInfo = new ResponseImageInfo()
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            ActualHeight = RandomGenerator.LongMaker.Get(),
                            ActualWidth = RandomGenerator.LongMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Height = RandomGenerator.LongMaker.Get(),
                            Width = RandomGenerator.LongMaker.Get(),
                        },
                        Name = RandomGenerator.StringMaker.Get(),
                        Selected = RandomGenerator.BoolMaker.Get(),
                    },
                   CancelDate = RandomGenerator.LongMaker.Get()
                }
            };
        }

        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = null,
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(0),
                Count = 0,
                Message = null,
                Ott = null,
                Result = new ResponseBlockInfo
                {
                    Amount = null,
                    UniqueId = null,
                    BlockedUser = new ResponseBlockedUser()
                    {
                        Id = null,
                        Name = null,
                        ProfileImage = null,
                        SsoId = null,
                        SsoIssuerCode = null,
                    },
                    CauseType = null,
                    BranchCode = null,
                    BlockEndDate = null,
                    CreationDate = null,
                    Description = null,
                    Currency = new ResponseCurrency()
                    {
                        Code = null,
                        Name = null
                    },
                    Id = null,
                    Issuer = new ResponseBlockedUser()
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
                        Title = null
                    },
                    SrcWallet = null,
                    Status = null,
                    Type = null,
                    UnblockAmount = null,
                    Wallet = new ResponseWallet()
                    {
                        Code = null,
                        Name = null
                    },
                    WillBeBlockAmount = null,
                    UnblockInfoSrvList = new List<ResponseUnblockInfoSrvList>
                    {
                        new ResponseUnblockInfoSrvList()
                        {
                            CreationDate = null,
                            Id = null,
                            Issuer = new ResponseBlockedUser()
                            {
                                Id = null,
                                Name = null,
                                ProfileImage = null,
                                SsoId = null,
                                SsoIssuerCode = null,
                            },
                            UnblockInfoLetterSrv = new ResponseUnblockInfoLetter()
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
                        }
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
                    CancelDate = null
                }
            };

        }
    }
}
