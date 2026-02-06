using Xunit;
using System.Collections.Generic;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.BlockerAgentProperties
{
    internal class BlockerAgent : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidDataModel
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.BlockCheque)}.{nameof(BlockChequeTest.BlockerAgent)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    })
                    ),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    })
                    )
                };

                return theoryData;
            }
        }
    }
}
