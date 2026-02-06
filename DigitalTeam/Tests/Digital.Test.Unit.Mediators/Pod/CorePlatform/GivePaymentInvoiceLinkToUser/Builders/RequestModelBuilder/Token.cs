using System;
using System.Collections.Generic;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;
using Digital.Test.Unit.Shared.Helpers;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.RequestModelBuilder
{
    public class Token : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.Token)}", c =>c=String.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.Token)}", c =>c=null),
                    })),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Token)}", c => c=" ")
                    })),
                };

                return theoryData;
            }
        }
    }
}
