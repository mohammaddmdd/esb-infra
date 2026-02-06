using System;
using System.Collections.Generic;
using System.Text;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GetRedirectUri.Builders.RequestModelBuilder
{
    public class Offset : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.Offset)}", c => c=string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.Offset)}", c => c=null)
                    })),
                };

                return theoryData;
            }
        }
    }
}
