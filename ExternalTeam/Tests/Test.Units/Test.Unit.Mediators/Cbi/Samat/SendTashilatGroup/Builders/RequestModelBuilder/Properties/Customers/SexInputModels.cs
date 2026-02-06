using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Builders.RequestModelBulder.Properties.Customers
{
    public class SexInputModels : RequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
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
                                    PropertyName = "Customer.Sex"
                                }
                            }),
                        ExtraData=new[] { "Customer.Sex" }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.Sex",
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { "Customer.Sex" }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.Sex",
                                    Destruction=d=>null
                                }
                            }),
                         ExtraData=new[] { "Customer.Sex" }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.Sex",
                                    Destruction=d=>RandomGenerator.StringMaker.Get()
                                }
                            }),
                         ExtraData=new[] { "Customer.Sex" }
                    }
                };

                return theoryData;
            }
        }
    }
}
