using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.InputRequests;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.RequestModelBuilders.ExceptionsProperties
{
    public class FromDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.FromDate)}",c => RandomGenerator.StringMaker.Get())
                    })),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> OutputFromDateDefaultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.FromDate)}",c => "1401/02/07 17:20:30")
                    }))
                };

                return theoryData;
            }
        }
    }
}
