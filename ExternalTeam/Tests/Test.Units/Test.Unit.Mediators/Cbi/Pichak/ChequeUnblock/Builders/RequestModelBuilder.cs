using System.Collections.Generic;
using Mediator.Pichak.ChequeUnblock;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeUnblock.Builders
{
    public class RequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var validModel = BuildRandomModel();
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(RequestModel.SayadId),
                                    Destruction = s => RandomGenerator.StringMaker.Get(18),
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.EmptyField.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(RequestModel.SayadId),
                                    Destruction = s => string.Empty,
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(RequestModel.SayadId),
                                }
                            })
                    },                    
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(RequestModel.RequestDate),
                                    Destruction = s => "13980913103990",
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidBase64Length.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(RequestModel.RequestDate),
                                    Destruction = s => "139809131039500",
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.EmptyField.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.UnblockerAgent)}.{nameof(UnblockerAgent.IdCode)}",
                                    Destruction = s => string.Empty
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.UnblockerAgent)}.{nameof(UnblockerAgent.IdType)}",
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.UnblockerAgent)}.{nameof(UnblockerAgent.IdType)}",
                                    Destruction = s => null
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.UnblockerAgent)}.{nameof(UnblockerAgent.IdType)}",
                                    Destruction = s => null
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt(), RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(validModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.LetterDate)}",
                                    Destruction = s => "14000750"
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.Unblocker)}",
                                },
                            })
                    },
                };

                return theoryData;
            }
        }

        #region Private Methods
        private static RequestModel BuildRandomModel()
        {
            return new RequestModel
            {
                SayadId = ValidTestData.SayadId,
                LetterDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),                
                RequestDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Unblocker = new Unblocker()
                {
                    ShahabId = ValidTestData.ShahabId,
                    IdCode = ValidTestData.NationalCode,
                    IdType = RandomGenerator.IntegerMaker.Get(1, 4)
                },
                UnblockerAgent = new UnblockerAgent()
                {
                    ShahabId = ValidTestData.ShahabId,
                    IdCode = ValidTestData.NationalCode,
                    IdType = RandomGenerator.IntegerMaker.Get(1, 3)
                },
                LetterNumber = RandomGenerator.StringMaker.GetNumeric(50)
            };
        }
        #endregion
    }
}
