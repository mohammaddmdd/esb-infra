using System.Collections.Generic;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
namespace Test.Unit.Mediators.Pod.Notinou.AddProfile.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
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
                         DestructionSetting.Set($"{nameof(Response.HasError)}",c=>true),
                         DestructionSetting.Set($"{nameof(Response.Price)}",c=>RandomGenerator.DecimalMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.Status)}",c=>RandomGenerator.IntegerMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.TotalCount)}",c=>RandomGenerator.DecimalMaker.Get()),

                    }))
                };

                return theoryData;
            }
        }
    }
}
