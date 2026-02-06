using Xunit;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.PayInvoiceByCredit.Models;

namespace Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit.Builders.RequestModelBuilder
{
    public class Token : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                    {
                        InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                        {
                             DestructionSetting.Set($"{nameof(InputRequest.Token)}",c => string.Empty)
                        })),

                        InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                        {
                             DestructionSetting.Set($"{nameof(InputRequest.Token)}")
                        })),

                        InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                        {
                             DestructionSetting.Set($"{nameof(InputRequest.Token)}",c => null)
                        })),
                    };

                return theoryData;
            }
        }
    }
}
