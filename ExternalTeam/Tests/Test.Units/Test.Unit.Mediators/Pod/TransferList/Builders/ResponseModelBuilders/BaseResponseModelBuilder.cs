using Mediator.Ex.Pod.TransferList.Models;
using Mediator.Ex.Pod.TransferList.Models.ResponseModels;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.TransferList.Builders.ResponseModelBuilders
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
                ReferenceNumber = "162612702",
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(0),
                Message = "عمليات با موفقيت انجام شد",
                HasError = false,
                Result = new List<ResponseTransferTransaction>
                {
                    new ResponseTransferTransaction
                    {
                        Id = RandomGenerator.IntegerMaker.Get(),
                        CustomerProfile = new ResponseCustomerProfileSrv
                        {
                            FirstName = RandomGenerator.StringMaker.Get(),
                            LastName = RandomGenerator.StringMaker.Get(),
                            NickName = RandomGenerator.StringMaker.Get(),
                            JoinDate = RandomGenerator.LongMaker.Get(),
                            UserId = RandomGenerator.LongMaker.Get(),
                            UserName = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.Get(),
                            RegisteredInSayyah = RandomGenerator.BoolMaker.Get(),
                        },
                        RequestDate = RandomGenerator.LongMaker.Get(),
                        TransferDate = RandomGenerator.LongMaker.Get(),
                        CancelDate = RandomGenerator.LongMaker.Get(),
                        Amount = RandomGenerator.LongMaker.Get(),
                        UniqueId = RandomGenerator.StringMaker.Get(),
                        Description = RandomGenerator.StringMaker.Get(),
                        ToolId = RandomGenerator.StringMaker.Get(),
                        ToolCode = RandomGenerator.StringMaker.Get(),
                        Type = RandomGenerator.StringMaker.Get(),
                        Status = RandomGenerator.StringMaker.Get(),
                        Wallet = new ResponseWalletSrv
                        {
                            Code = RandomGenerator.StringMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                        },
                        Currency = new ResponseCurrency
                        {
                            Code = RandomGenerator.StringMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                        },
                        DestUser = new ResponseDestUserSrv
                        {
                            Id = RandomGenerator.LongMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode = RandomGenerator.IntegerMaker.Get(),
                            ProfileImage = RandomGenerator.StringMaker.Get(),
                        }
                    }

                }
            };
        }
    }
}
