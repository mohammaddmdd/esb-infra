using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.AcceptCheque.Models;
using Xunit;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.Properties
{
    public class Accept : BaseRequestModelBuilder
    {

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Accept)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Accept)}", c=>null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Accept)}", c=>3)
                    })),
                };
            }
        }

    }
}
