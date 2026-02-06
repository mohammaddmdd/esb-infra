using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.AcceptCheque.Models;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.Properties
{
    public class AcceptDescription : BaseRequestModelBuilder
    {

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.AcceptDescription)}", c=> RandomGenerator.StringMaker.Get(500))
                    })),
                };
            }
        }

    }
}
