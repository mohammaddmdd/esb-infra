using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.ChequeBlockProperties
{
    internal class LetterNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.BlockCheque)}.{nameof(BlockChequeTest.LetterNumber)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName,c => RandomGenerator.StringMaker.GetNumeric(51))
                    }),
                    new []{ propertyName }
                    )
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> ValidDataModel
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.BlockCheque)}.{nameof(BlockChequeTest.LetterNumber)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    })
                    ),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => string.Empty)
                    })
                    ),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    })
                    )
                };

                return theoryData;
            }
        }
    }
}
