using System.Collections.Generic;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile.ResponseModelBuilders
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
