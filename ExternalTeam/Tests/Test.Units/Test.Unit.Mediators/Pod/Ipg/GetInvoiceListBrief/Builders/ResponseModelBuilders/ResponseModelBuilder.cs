using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Shared;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.ResponseModelBuilders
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
                         DestructionSetting.Set($"{nameof(Response.Result)}",c=>null),
                         DestructionSetting.Set($"{nameof(Response.ReferenceNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(15)),
                         DestructionSetting.Set($"{nameof(Response.Message)}",c=>RandomGenerator.StringMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.Count)}",c=>RandomGenerator.StringMaker.GetNumeric(1)),
                         DestructionSetting.Set($"{nameof(Response.Ott)}",c=>RandomGenerator.StringMaker.Get()),
                    }))
                };

                return theoryData;
            }
        }
    }
}
