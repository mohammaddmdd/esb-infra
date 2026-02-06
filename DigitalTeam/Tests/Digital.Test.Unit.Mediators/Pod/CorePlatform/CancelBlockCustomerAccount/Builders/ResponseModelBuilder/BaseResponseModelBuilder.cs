using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelBlockCustomerAccount.Builders.ResponseModelBuilder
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
                Result = new ResponseResult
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
                    BranchCode = RandomGenerator.DecimalMaker.Get(),
                    BlockEndDate = RandomGenerator.LongMaker.Get(),
                    CreationDate = RandomGenerator.LongMaker.Get(),
                    Description = RandomGenerator.StringMaker.Get(),
                    Currency = new ResponseCurrency()
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get()
                    },
                    Id = RandomGenerator.LongMaker.Get(),
                    Issuer = new ResponseIssuer()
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
                    CancelDate = RandomGenerator.LongMaker.Get(),
                },
            };

        }
        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = "0",
                Count = 0,
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseResult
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
                    Issuer = new ResponseIssuer()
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
                    CancelDate = null,
                },
            };
        }
    }
}
