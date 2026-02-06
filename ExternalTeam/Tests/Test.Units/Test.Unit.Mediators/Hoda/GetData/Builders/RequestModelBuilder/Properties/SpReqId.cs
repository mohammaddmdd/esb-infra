using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Hoda.GetData.Models;

namespace Test.Unit.Mediators.Hoda.GetData.Builders.RequestModelBuilder.Properties
{
    public class SpReqId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },DestructionMethod(string.Empty)),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },DestructionMethod()),                    

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.SpReqId)}")
                    })),
                };
                return theoryData;
            }
        }

        private static string DestructionMethod(object destructType = null)
        {
            var PropertyName = nameof(InputRequest.SpReqId);
            return DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{PropertyName}",c=>destructType)
                    });
        }
    }
}