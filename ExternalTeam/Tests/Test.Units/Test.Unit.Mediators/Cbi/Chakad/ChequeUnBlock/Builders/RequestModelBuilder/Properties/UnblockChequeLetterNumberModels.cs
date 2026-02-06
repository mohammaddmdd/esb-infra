using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.RequestModelBuilder.Properties
{
    public class UnblockChequeLetterNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                var propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x=>x.UnblockCheque.LetterNumber);
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>RandomGenerator.StringMaker.Get(55))
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }

    }
}