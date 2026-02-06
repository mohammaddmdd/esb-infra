//using Xunit;
//using Test.Unit.Shared.Models;
//using Test.Unit.Shared.Helpers;
//using Test.Unit.Infrastructure;
//using System.Collections.Generic;
//using Test.Unit.Shared.Resources;
//using Test.Unit.Shared.Generators;
//using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Models;

//namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Builders.RequestModelBuilder.Properties
//{
//    internal class Organization : BaseRequestModelBuilder
//    {
//        public static TheoryData<InputTest> InvalidModel
//        {
//            get
//            {
//                var theoryData = new TheoryData<InputTest>()
//                {
//                    InputTest.Set(new [] { RsCodeResource.InvalidOrganization.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(InputRequest.Organization)}")
//                    })),

//                    InputTest.Set(new [] { RsCodeResource.InvalidOrganization.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(InputRequest.Organization)}", c => string.Empty)
//                    })),

//                    InputTest.Set(new [] { RsCodeResource.InvalidOrganization.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(InputRequest.Organization)}", c => RandomGenerator.StringMaker.Get())
//                    })),

//                    InputTest.Set(new [] { RsCodeResource.InvalidOrganization.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(InputRequest.Organization)}", c => RandomGenerator.IntegerMaker.Get(3,9))
//                    })),
//                };
//                return theoryData;
//            }
//        }
//    }
//}