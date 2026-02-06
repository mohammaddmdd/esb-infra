using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.PayInstallment.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallment.Builders.RequestModelBuilder
{
    public class BaseRequestBuilder
    {
        public static InputRequestModelTest ValidModel { get; }
        static BaseRequestBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson()),
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.RespiteSerial),
                                }
                            }),ExtraData = null
                    }

                };
                return theoryData;
            }
        }


        public static TheoryData<InputTest> FaliledModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.LoanNumber),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.LoanNumber) },
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.DepositNumber),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.DepositNumber) },
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.Amount),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.Amount) },
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.Amount),
                                    Destruction= (obj)=>{ return RandomGenerator.StringMaker.Get(); }
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.Amount) },
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.Amount),
                                    Destruction= (obj)=>{ return string.Empty; }
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.Amount) },
                    },
                };
                return theoryData;
            }
        }
        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                LoanNumber = RandomGenerator.StringMaker.Get(),
                RespiteSerial = RandomGenerator.StringMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.IntegerMaker.Get().ToString(),
            };
        }
    }
}
