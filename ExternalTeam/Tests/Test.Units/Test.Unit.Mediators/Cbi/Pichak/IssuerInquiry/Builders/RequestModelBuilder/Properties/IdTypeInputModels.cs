using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.RequestModelBuilder.Properties
{
    public class IdTypeInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.IdType)}")
                    }),new[] { nameof(InputRequestTest.IdType) }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IdType)}",c=>null)
                    }),new[] { nameof(InputRequestTest.IdType) })                                      
                };

                return theoryData;
            }
        }
    }
}
