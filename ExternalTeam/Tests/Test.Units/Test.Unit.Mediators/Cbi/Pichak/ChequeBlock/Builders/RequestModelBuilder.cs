using System.Collections.Generic;
using Mediator.Pichak.ChequeBlock;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeBlock.Builders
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
                                    PropertyName = nameof(RequestModel.ReasonCode),
                                    Destruction = s => string.Empty,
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
                                    PropertyName = $"{nameof(RequestModel.BlockerAgent)}.{nameof(BlockerAgent.IdCode)}",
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
                                    PropertyName = $"{nameof(RequestModel.BlockerAgent)}.{nameof(BlockerAgent.IdType)}",
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(RequestModel.BlockerAgent)}.{nameof(BlockerAgent.IdType)}",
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
                                    PropertyName = $"{nameof(RequestModel.BlockerAgent)}.{nameof(BlockerAgent.IdType)}",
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
                                    PropertyName = $"{nameof(RequestModel.Blocker)}",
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
                ReasonCode = RandomGenerator.IntegerMaker.Get(1, 10).ToString().PadLeft(2, '0'),
                RequestDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Blocker = new Blocker()
                {
                    ShahabId = ValidTestData.ShahabId,
                    IdCode = ValidTestData.NationalCode,
                    IdType = RandomGenerator.IntegerMaker.Get(1, 4)
                },
                BlockerAgent = new BlockerAgent()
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
