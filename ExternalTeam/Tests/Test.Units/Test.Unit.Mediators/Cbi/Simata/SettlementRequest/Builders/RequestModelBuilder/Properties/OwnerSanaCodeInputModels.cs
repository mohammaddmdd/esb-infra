using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Builders.RequestModelBuilder.Properties
{
    public class OwnerSanaCodeInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidData
        {
            get
            {
                var property = nameof(InputRequestTest.OwnerSanaCode);
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                        {
                            DestructionSetting.Set($"{property}", c => string.Empty)
                        })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                        {
                            DestructionSetting.Set($"{property}", c => null)
                        })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                        {
                            DestructionSetting.Set($"{property}")
                        })
                    },
                };

                return theoryData;
            }
        }
    }
}
