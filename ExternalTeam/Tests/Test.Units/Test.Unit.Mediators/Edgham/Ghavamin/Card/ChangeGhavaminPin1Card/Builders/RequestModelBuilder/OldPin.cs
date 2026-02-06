using System.Collections.Generic;
using Mediator.Edgham.ChangeGhavaminPin1Card.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Edgham.Ghavamin.Card.ChangeGhavaminPin1Card.Builders.RequestModelBuilder
{
    public class OldPin : BaseModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                     InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                     DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                     {
                          DestructionSetting.Set($"{nameof(InputRequest.OldPin)}",c => string.Empty)
                     })),

                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                     DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                     {
                          DestructionSetting.Set($"{nameof(InputRequest.OldPin)}")
                     })),

                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                     DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                     {
                          DestructionSetting.Set($"{nameof(InputRequest.OldPin)}",n => null)
                     })),
                };
                return theoryData;
            }
        }        
    }
}
