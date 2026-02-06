using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.TransferProperties
{
    public class ToIban : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = "transfer.toIban";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get(25))
                    }),
                    new []{ propertyName }
                    ),
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get(27))
                    }),
                    new []{ propertyName }
                    ),
                };

                return theoryData;
            }
        }
    }
}
