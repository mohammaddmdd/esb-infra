using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class BlockAmount : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidBlockAmount },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.BlockAmount)}",c=>-1)
                    //}),new object[]{(int)AhkamRsCodeType.InvalidBlockAmount }),
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidBlockAmount },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.BlockAmount)}",c=>0)
                    //}),new object[]{(int)AhkamRsCodeType.InvalidBlockAmount }),
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidBlockAmount },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.BlockAmount)}")
                    //}),new object[]{(int)AhkamRsCodeType.InvalidBlockAmount }),
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidBlockAmount },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.BlockAmount)}",c=>string.Empty)
                    //}),new object[]{(int)AhkamRsCodeType.InvalidBlockAmount }),
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidBlockAmount },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.BlockAmount)}",c=>null)
                    //}),new object[]{(int)AhkamRsCodeType.InvalidBlockAmount }),
                    //InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidDecimalBlockAmount },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.BlockAmount)}",c=>1.1111111111)
                    //}),new object[]{(int)AhkamRsCodeType.InvalidDecimalBlockAmount }),
                };
                return theoryData;
            }
        }
    }
}
