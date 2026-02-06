using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.InquiryBranchFile.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.RequestModelBuilder.Properties
{
    public class ShahabId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },DestructionMethod(string.Empty)),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },DestructionMethod()),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },DestructionMethod(RandomGenerator.StringMaker.GetNumeric(17))),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.ShahabId)}")
                    })),
                };
                return theoryData;
            }
        }

        private static string DestructionMethod(object destructType = null)
        {
            var PropertyName = nameof(InputRequest.ShahabId);
            return DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{PropertyName}",c=>destructType)
                    });
        }
    }
}
