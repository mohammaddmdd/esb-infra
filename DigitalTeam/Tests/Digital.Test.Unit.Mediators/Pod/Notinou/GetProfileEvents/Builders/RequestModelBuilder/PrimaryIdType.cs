using Xunit;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Digital.Test.Unit.Shared.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.RequestModelBuilder
{
    public class PrimaryIdType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryIdType)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryIdType)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PrimaryIdType)}", c => null)
                    })),
                };

                return theoryData;
            }
        }
    }
}
