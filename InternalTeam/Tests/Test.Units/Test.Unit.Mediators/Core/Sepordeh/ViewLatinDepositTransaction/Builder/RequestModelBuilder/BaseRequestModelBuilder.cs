using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.ViewLatinDepositTransaction.Model;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.ViewLatinDepositTransaction.Builder.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();

        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson()) ,
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.FromDate), c => null)
                                    })),
                     InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ToDate), c => null)
                                    })),
                     InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.FromTime), c => null)
                                    })),
                      InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ToTime), c => null)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.TransactionCount), c => null)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.TransactionCount), c => string.Empty)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ShowCreditorTransactions), c => null)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ShowCreditorTransactions), c => string.Empty)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ShowDebtorTransactions), c => null)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ShowDebtorTransactions), c => string.Empty)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.AmountTo), c => null)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.AmountTo), c => string.Empty)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.AmountFrom), c => null)
                                    })),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.AmountFrom), c => string.Empty)
                                    }))
                };

                return theoryData;
            }
        }


        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.DepositNumber), c => null)
                                    }),new [] {nameof(InputRequestModelTest.DepositNumber) }),

                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.CurrencyIsoCode), c => null)
                                    }),new [] {nameof(InputRequestModelTest.CurrencyIsoCode) }),

                      InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.CurrencyIsoCode), c => string.Empty)
                                    }),new [] {nameof(InputRequestModelTest.CurrencyIsoCode) }),

                      InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.DepositNumber), c => string.Empty)
                                    }),new [] {nameof(InputRequestModelTest.DepositNumber) }),

                      InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.FromDate), c => string.Empty)
                                    }),new [] {nameof(InputRequestModelTest.FromDate) }),

                      InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ToDate), c => string.Empty)
                                    }),new [] {nameof(InputRequestModelTest.ToDate) }),

                     InputTest.Set(new [] { RsCodeResource.InvalidDateOrTime.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.FromTime), c => string.Empty)
                                    }),new [] {nameof(InputRequestModelTest.FromTime) }),

                     InputTest.Set(new [] { RsCodeResource.InvalidDateOrTime.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.ToTime), c => string.Empty)
                                    }),new [] {nameof(InputRequestModelTest.ToTime) }),
                       InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.AmountFrom), c => RandomGenerator.StringMaker.Get())
                                    }),new [] {nameof(InputRequestModelTest.AmountFrom) }),
                        InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                                    {
                                         DestructionSetting.Set(nameof(InputRequestModelTest.AmountTo), c => RandomGenerator.StringMaker.Get())
                                    }),new [] {nameof(InputRequestModelTest.AmountTo) }),
                                        };

                return theoryData;
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                DepositNumber = RandomGenerator.StringMaker.GetNumeric(12),
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                AmountFrom = RandomGenerator.StringMaker.GetNumeric(6),
                AmountTo = RandomGenerator.StringMaker.GetNumeric(6),
                ShowCreditorTransactions = RandomGenerator.BoolMaker.Get().ToString(),
                ShowDebtorTransactions = RandomGenerator.BoolMaker.Get().ToString(),
                TransactionCount = RandomGenerator.StringMaker.GetNumeric(2),
                CurrencyIsoCode = RandomGenerator.StringMaker.Get(),
                FromTime = RandomGenerator.StringMaker.GetDateTimeNow("HH:mm:ss"),
                ToTime = RandomGenerator.StringMaker.GetDateTimeNow("HH:mm:ss")
            };
        }

    }
}
