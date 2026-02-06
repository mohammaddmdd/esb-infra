using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models;
using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels;

namespace Test.Unit.Mediators.Pod.Ipg.LoanContractListByInvoice.Builders.ResponseModelBuilder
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
                         DestructionSetting.Set("hasError",c => true),
                         DestructionSetting.Set("message",c => "اجازه دسترسی به این سرویس را ندارید"),
                         DestructionSetting.Set("errorCode",c => RandomGenerator.IntegerMaker.Get(0,10)),
                         DestructionSetting.Set("result"),
                    }))
                };

                return theoryData;
            }
        }
    }
}
