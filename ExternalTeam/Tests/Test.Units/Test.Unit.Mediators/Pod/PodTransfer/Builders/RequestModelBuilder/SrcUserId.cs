using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Pod.PodTransfer.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.PodTransfer.Builders.RequestModelBuilder
{
    public class SrcUserId :BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.SrcUserId)}",c=>string.Empty)
                    })),
                };

                return theoryData;
            }
        }
    }
}
