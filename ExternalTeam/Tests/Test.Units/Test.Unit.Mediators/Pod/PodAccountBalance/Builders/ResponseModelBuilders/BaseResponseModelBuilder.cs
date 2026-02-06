using System;
using System.Collections.Generic;
using Mediator.Ex.Pod.PodAccountBalance.Models;
using Mediator.Ex.Pod.PodAccountBalance.Models.ResponseModels;
using Mediator.Ex.Pod.PodAccountBalance.Models.ResultModels;
using Mediator.Ex.Pod.PodAccountBalance.ResponseModels;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.PodAccountBalance.Builders.ResponseModelBuilders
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
                Message= "عمليات با موفقيت انجام شد",
                HasError = false,
                Result = new ResponsePodAccountBalance
                {
                    Id = RandomGenerator.LongMaker.Get(),
                    Amount = RandomGenerator.LongMaker.Get(),
                    Currency = new ResponseCurrency
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get()
                    },
                    Wallet = "PODLAND_WALLET",
                    WalletName = RandomGenerator.StringMaker.Get(),
                    UniqueId = RandomGenerator.StringMaker.Get(),
                    Block = RandomGenerator.BoolMaker.Get(),
                    Active = RandomGenerator.BoolMaker.Get(),
                    IsAutoSettle = RandomGenerator.BoolMaker.Get(),
                    HasWillBeBlock = RandomGenerator.BoolMaker.Get(),
                    HasWithdrawBlock = RandomGenerator.BoolMaker.Get(),
                    DebtAmount = RandomGenerator.LongMaker.Get(),
                    Pan = RandomGenerator.StringMaker.Get(),
                    CardActive = RandomGenerator.BoolMaker.Get(),
                    GrantorSupplyAccount = new ResponseGrantorSupplyAccount
                    {
                        HasMore = RandomGenerator.BoolMaker.Get(),
                        GrantorSupplyAmounts = new List<ResultGrantorSupplyAmount>
                            {
                                new ResultGrantorSupplyAmount()
                                {
                                    SupplyUsedAmount = RandomGenerator.LongMaker.Get(),
                                    SupplyBlockAmount = RandomGenerator.LongMaker.Get(),
                                    SupplyTotalAmount = RandomGenerator.LongMaker.Get(),
                                    ContractId = RandomGenerator.LongMaker.Get()
                                }
                            }
                    },
                    Cartable = RandomGenerator.BoolMaker.Get()
                }

            };
        }
    }
}

