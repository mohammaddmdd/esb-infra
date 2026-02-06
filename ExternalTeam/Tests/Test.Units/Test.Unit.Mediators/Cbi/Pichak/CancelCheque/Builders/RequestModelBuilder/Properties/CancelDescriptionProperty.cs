using System.Collections.Generic;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Pichak.CancelCheque.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.RequestModelBuilder.Properties
{
    public class CancelDescriptionProperty : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheory
        {
            get
            {
                var propertyPath = nameof(InputRequest.CancelDescription);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>RandomGenerator.StringMaker.Get(500))
                    }),new[] { propertyPath }),
                };

                return theoryData;
            }
        }
    }
}
