using System;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.RequestModelBuilder
{
    public class InvoiceUid : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.InvoiceId)}", c =>c=String.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.InvoiceId)}", c =>c=null),
                    })),
                };

                return theoryData;
            }
        }
    }
}
