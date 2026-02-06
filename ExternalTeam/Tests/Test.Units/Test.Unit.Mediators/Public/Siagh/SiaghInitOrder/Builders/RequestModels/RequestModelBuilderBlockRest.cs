using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Resources.ThirdParty;
using Xunit;

namespace Test.Unit.Mediators.Public.Siagh.SiaghInitOrder.Builders.RequestModels
{
    public class RequestModelBuilderBlockRest : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ 3 },
                    DestructionHelper.DestructJson(ValidBlockModelRest,new List<DestructionSetting>(){
                        DestructionSetting.Set($"AccountNumber",c => string.Empty)
                    })),

                    InputTest.Set(new []{ 3 },
                    DestructionHelper.DestructJson(ValidBlockModelRest,new List<DestructionSetting>(){
                        DestructionSetting.Set($"AccountNumber")
                    })),

                    InputTest.Set(new []{ 3 },
                    DestructionHelper.DestructJson(ValidBlockModelRest,new List<DestructionSetting>(){
                        DestructionSetting.Set($"AccountNumber",c => null)
                    })),

                    InputTest.Set(new []{ 3 },
                    DestructionHelper.DestructJson(ValidBlockModelRest,new List<DestructionSetting>(){
                        DestructionSetting.Set($"AccountNumber",c => RandomGenerator.StringMaker.GetNumeric(23))
                    })),

                    InputTest.Set(new []{ 3 },
                    DestructionHelper.DestructJson(ValidBlockModelRest,new List<DestructionSetting>(){
                        DestructionSetting.Set($"AccountNumber",c => RandomGenerator.StringMaker.GetNumeric(25))
                    })),

                    InputTest.Set(new []{ 3 },
                    DestructionHelper.DestructJson(ValidBlockModelRest,new List<DestructionSetting>(){
                        DestructionSetting.Set($"AccountNumber",c => RandomGenerator.StringMaker.Get(24))
                    }))
                };

                return theoryData;
            }
        }
    }
}
