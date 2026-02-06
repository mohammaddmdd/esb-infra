using Mediator.Ex.Pod.PodUploadFile.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Tilin.PodUploadFile.Builders.RequestModelBuilder;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Tilin.PodUploadFile.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder: BaseResponseModelBuilder
    {        
        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.Status)}",c=>RandomGenerator.IntegerMaker.NotEqual(200)),
                         DestructionSetting.Set($"{nameof(Response.Error)}",c=>RandomGenerator.StringMaker.Get()),
                    }))                                     
                };

                return theoryData;
            }
        }        
    }
}
