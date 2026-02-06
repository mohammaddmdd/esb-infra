using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class DueDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {                    
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidDueDateFormat },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.DueDate)}",c=>PersianDateTimeHelper.Now.ToString("yyyy/MM/dd HH:mm:ss"))
                    //}),new object[]{(int)AhkamRsCodeType.InvalidDueDateFormat  }),


                    //InputTest.Set(new [] { (int)AhkamRsCodeType.DueDateHasPassed },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.DueDate)}",c=>PersianDateTimeHelper.Now.AddDays(-1).ToString("yyyy/MM/dd"))
                    //}),new object[]{ (int)AhkamRsCodeType.DueDateHasPassed }),
                };
                return theoryData;
            }
        }
    }
}
