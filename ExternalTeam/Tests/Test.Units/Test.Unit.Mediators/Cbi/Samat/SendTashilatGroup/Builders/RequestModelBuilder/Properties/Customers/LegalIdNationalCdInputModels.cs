using ServiceBus.ApiGateway.Core.Business.Exceptions;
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
    public class LegalIdNationalCdInputModels : RequestModelBuilder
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
                                    PropertyName = "Customer.LegalId",
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.NationalCd",
                                }
                            }),
                        ErrorLists= new List<ErrorItem>{new ErrorItem { Code = 4027,ParamName= "LegalId",ParamPath= "Customer.LegalId" }, new ErrorItem { Code = 4027, ParamName = "NationalCd", ParamPath = "Customer.NationalCd" } }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.LegalId",
                                    Destruction=d=>string.Empty
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.NationalCd",
                                     Destruction=d=>string.Empty
                                }
                            }),
                         ErrorLists= new List<ErrorItem>{new ErrorItem { Code = 4027,ParamName= "LegalId",ParamPath= "Customer.LegalId" }, new ErrorItem { Code = 4027, ParamName = "NationalCd", ParamPath = "Customer.NationalCd" } }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.LegalId",
                                    Destruction=d=>null
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.NationalCd",
                                     Destruction=d=>null
                                }
                            }),
                         ErrorLists= new List<ErrorItem>{new ErrorItem { Code = 4027,ParamName= "LegalId",ParamPath= "Customer.LegalId" }, new ErrorItem { Code = 4027, ParamName = "NationalCd", ParamPath = "Customer.NationalCd" } }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.LegalId",
                                    Destruction=d=>RandomGenerator.StringMaker.Get()
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = "Customer.NationalCd",
                                     Destruction=d=>RandomGenerator.StringMaker.Get()
                                }
                            }),
                         ErrorLists= new List<ErrorItem>{new ErrorItem { Code = 3154,ParamName= "LegalId",ParamPath= "Customer.LegalId" }, new ErrorItem { Code = 3154, ParamName = "NationalCd", ParamPath = "Customer.NationalCd" } }
                    }
                };

                return theoryData;
            }
        }
    }
}
