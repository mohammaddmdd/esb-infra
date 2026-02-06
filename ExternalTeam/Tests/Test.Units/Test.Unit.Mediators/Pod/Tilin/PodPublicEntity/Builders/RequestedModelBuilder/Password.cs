using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Pod.PodPublicEntity.Models;
using Test.Unit.Mediators.Pod.Tilin.Builders.RequestedModelBuilder;
using BaseModelBuilder = Test.Unit.Mediators.Pod.Tilin.Builders.RequestedModelBuilder.BaseModelBuilder;

namespace Test.Unit.Mediators.Pod.Tilin.PodPublicEntity.Builders.RequestedModelBuilder
{
    public class Password : BaseModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt(), RsCodeResource.PasswordNotRequired.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.UniqueLink)}", c=> true),
                         DestructionSetting.Set($"{nameof(InputRequest.Password)}", c=> "1234")
                    })),
                };

                return theoryData;
            }
        }
    }
}
