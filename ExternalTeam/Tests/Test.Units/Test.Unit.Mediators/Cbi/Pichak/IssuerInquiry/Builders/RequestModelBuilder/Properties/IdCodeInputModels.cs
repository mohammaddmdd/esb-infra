using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.RequestModelBuilder.Properties
{
    public class IdCodeInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.IdCode)}")
                    }),new[] { nameof(InputRequestTest.IdCode) }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IdCode)}",c=>null)
                    }),new[] { nameof(InputRequestTest.IdCode) }),
                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IdCode)}",c=>string.Empty)
                    }),new[] { nameof(InputRequestTest.IdCode) })                    
                };

                return theoryData;
            }
        }
    }
}
