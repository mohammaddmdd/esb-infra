using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.IntelligentQManaging.USSDService.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.RequestModelBuilder.Properties
{
    public class PhoneNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidMode
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>(){
                        DestructionSetting.Set($"{nameof(InputRequest.PhoneNumber)}",c=> string.Empty)
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>(){
                        DestructionSetting.Set($"{nameof(InputRequest.PhoneNumber)}")
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>(){
                        DestructionSetting.Set($"{nameof(InputRequest.PhoneNumber)}",c=>null)
                    }))
                };
                return theoryData;
            }
        }
    }
}
