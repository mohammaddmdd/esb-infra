using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.BlockerAgentProperties
{
    public class IdTypeBlockerAgent : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.BlockCheque)}.{nameof(BlockChequeTest.BlockerAgent)}.{nameof(BlockerTest.IdType)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get())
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

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),
                    new []{ propertyName }
                    )
                };

                return theoryData;
            }
        }
    }
}
