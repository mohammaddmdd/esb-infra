using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.RequestModelBuilder.Properties
{
    public class IdCodeInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.EmptyField.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.IdCode),
                                    Destruction=d=>string.Empty
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequestTest.IdCode) }
                    },
                        new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.IdCode)
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequestTest.IdCode) }
                    },
                       new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.IdCode),
                                    Destruction=d=>null
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequestTest.IdCode) }
                    }
                };

                return theoryData;
            }
        }
    }
}
