using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Builders.RequestModelBuilder.Properties
{
    public class RequestNumInputModels : RequestModelBuilder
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
                                    PropertyName = nameof(InputRequestTest.RequestNum),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequestTest.RequestNum) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.RequestNum),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.RequestNum) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.RequestNum),
                                    Destruction=d=>null
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.RequestNum) }
                    }
                };

                return theoryData;
            }
        }
    }
}
