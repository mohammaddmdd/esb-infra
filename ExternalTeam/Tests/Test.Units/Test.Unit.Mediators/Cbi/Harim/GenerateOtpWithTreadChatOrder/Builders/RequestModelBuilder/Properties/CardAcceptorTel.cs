using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Models;

namespace Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder.Properties
{
    public class CardAcceptorTel : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },DestructionMethod(string.Empty)),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },DestructionMethod()),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.CardAcceptorTel)}")
                    })),

                };
                return theoryData;
            }
        }

        private static string DestructionMethod(object destructType = null)
        {
            var PropertyName = nameof(InputRequest.CardAcceptorTel);
            return DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{PropertyName}",c=>destructType)
                    });
        }
    }
}
