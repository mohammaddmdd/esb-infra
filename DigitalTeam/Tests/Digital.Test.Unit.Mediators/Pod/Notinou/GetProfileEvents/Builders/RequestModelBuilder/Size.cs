using Xunit;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Digital.Test.Unit.Shared.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.RequestModelBuilder;
namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.RequestModelBuilder
{
    public class Size : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModelSizeExceed
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Size)}",c=>100)
                    })),
                };

                return theoryData;
            }
        }
    }
}
