using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetLoanInstallments.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetLoanInstallments.Builders.RequestModelBuilder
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
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.RespiteSerial) }
                    },
                       new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestModelTest.PageNumber),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestModelTest.PageNumber) }
                    },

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
                    }

                };
                return theoryData;
            }
        }
        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                LoanNumber = RandomGenerator.StringMaker.Get(),
                PageNumber = RandomGenerator.IntegerMaker.Get(),
                RespiteSerial = RandomGenerator.StringMaker.Get(),
            };
        }

    }
}
