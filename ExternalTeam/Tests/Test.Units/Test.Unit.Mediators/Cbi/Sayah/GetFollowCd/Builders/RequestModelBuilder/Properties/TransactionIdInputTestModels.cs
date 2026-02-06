using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.RequestModelBuilder.Properties
{
    public class TransactionIdInputTest : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = nameof(InputRequestTest.TransactionId);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidTransactionNumber.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get())
                    }),
                    new []{ propertyName }
                    ),
                    InputTest.Set(new [] { RsCodeResource.InvalidTransactionNumber.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>$"{RandomGenerator.StringMaker.Get(5)}-{RandomGenerator.StringMaker.Get(5)}" )
                    }),
                    new []{ propertyName }
                    ),
                    InputTest.Set(new[] { RsCodeResource.InvalidTransactionNumber.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>$"{RandomGenerator.StringMaker.Get(5)}-{RandomGenerator.StringMaker.Get(5)}-{RandomGenerator.StringMaker.Get(5)}-{RandomGenerator.StringMaker.Get(5)}-{RandomGenerator.StringMaker.Get(5)}" )
                    }),
                    new[] { propertyName }
                    ),
                };

                return theoryData;
            }
        }
    }
}
