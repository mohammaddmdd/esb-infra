using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.RequestModelBuilder.Properties
{
    public class PromissoryIdInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var property = nameof(InputRequestTest.PromissoryId);
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                        {
                            DestructionSetting.Set($"{property}", c => string.Empty)
                        }),
                        ExtraData = new[] { property }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                        {
                            DestructionSetting.Set($"{property}", c => null)
                        }),
                        ExtraData = new[] { property }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                        {
                            DestructionSetting.Set($"{property}")
                        }),
                        ExtraData = new[] { property }
                    },
                };

                return theoryData;
            }
        }
    }
}