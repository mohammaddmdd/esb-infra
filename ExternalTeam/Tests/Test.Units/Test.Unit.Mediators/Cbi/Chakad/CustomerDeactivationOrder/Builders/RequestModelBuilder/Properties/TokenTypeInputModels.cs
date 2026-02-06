using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationOrder.Models;
namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationOrder.Builders.RequestModelBuilder.Properties
{
    public class TokenTypeInputModels:BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {                    
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TokenType)}")
                    }),new []{ nameof(InputRequestTest.TokenType) }),                    

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TokenType)}", c => RandomGenerator.IntegerMaker.Get(10,20))
                    }),new []{ nameof(InputRequestTest.TokenType) }),
                };

                return theoryData;
            }
        }
    }
}
