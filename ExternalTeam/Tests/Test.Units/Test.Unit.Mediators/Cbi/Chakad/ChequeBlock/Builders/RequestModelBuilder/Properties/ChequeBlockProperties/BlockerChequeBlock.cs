using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.ChequeBlockProperties
{
    public class BlockerChequeBlock : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.BlockCheque)}.{nameof(BlockChequeTest.Blocker)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),
                    new []{ propertyName }
                    ),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),
                    new []{ propertyName }
                    ),
                };

                return theoryData;
            }
        }
    }
}
