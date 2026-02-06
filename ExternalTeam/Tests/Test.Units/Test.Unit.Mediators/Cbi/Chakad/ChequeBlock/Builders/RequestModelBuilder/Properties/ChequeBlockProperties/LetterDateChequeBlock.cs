using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.ChequeBlockProperties
{
    internal class LetterDateChequeBlock : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.BlockCheque)}.{nameof(BlockChequeTest.LetterDate)}";
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName,c => RandomGenerator.StringMaker.GetNumeric(7))
                    }),
                    new []{ propertyName }
                    ),
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName,c => RandomGenerator.StringMaker.GetNumeric(9))
                    }),
                    new []{ propertyName }
                    ),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName,c => RandomGenerator.StringMaker.Get())
                    }),
                    new []{ propertyName }
                    ),

                     InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => "14002010112233")
                    }),
                    new []{ propertyName }
                    ),
                };

                return theoryData;
            }
        }
    }
}
