//using Mediator.IpgApi.TransferCardToCard;
//using System.Collections.Generic;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Helpers;
//using Test.Unit.Shared.Models;
//using Test.Unit.Shared.Resources;
//using Xunit;

//namespace Test.Unit.Mediators.Ipg.TransferCardToCard.Builders.RequestModelBuilder.Properties
//{
//    public class DestinationCardNumber : BaseRequestModelBuilder
//    {
//        public static TheoryData<InputTest> InvalidModel
//        {
//            get
//            {
//                var theoryData = new TheoryData<InputTest>()
//                {
//                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(IPGRequestModel.DestinationCardNumber)}",c => string.Empty)
//                    })),

//                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(IPGRequestModel.DestinationCardNumber)}")
//                    })),

//                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
//                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{nameof(IPGRequestModel.DestinationCardNumber)}",c => null)
//                    })),
//                };
//                return theoryData;
//            }
//        }
//    }
//}
