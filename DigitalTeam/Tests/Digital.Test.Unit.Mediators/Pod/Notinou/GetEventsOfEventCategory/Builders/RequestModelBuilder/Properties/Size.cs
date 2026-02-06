using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Builders.RequestModelBuilder.Properties
{
    public class Size : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ExceedMaxSizeModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Size)}", c => 100)
                    })),
                };

                return theoryData;
            }
        }
    }
}

