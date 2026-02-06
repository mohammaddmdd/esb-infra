using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.RequestModelBuilder.Properties
{
    public class SayadIdInputModels: BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {                
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SayadId)}")
                    }),new[] { nameof(InputRequestTest.SayadId) }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SayadId)}",c=>null)
                    }),new[] { nameof(InputRequestTest.SayadId) }),
                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SayadId)}",c=>string.Empty)
                    }),new[] { nameof(InputRequestTest.SayadId) }),
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SayadId)}",c=>RandomGenerator.StringMaker.Get(18))
                    }),new[] { nameof(InputRequestTest.SayadId) })
                };

                return theoryData;
            }
        }
    }
}
