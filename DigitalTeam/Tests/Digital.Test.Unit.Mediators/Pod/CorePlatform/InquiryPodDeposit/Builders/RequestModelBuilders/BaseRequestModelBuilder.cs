using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.InquiryPodDeposit.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> EmptyModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.UserId)}",c => c=string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.CellPhoneNumber)}",c => c = string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.PersonCode)}",c => c=string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}",c => c=string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.DepositNumber)}",c => c=string.Empty),
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c =>c=string.Empty),

                         DestructionSetting.Set($"{nameof(InputRequest.UserId)}",c => c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.CellPhoneNumber)}",c => c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.PersonCode)}",c => c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}",c => c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.DepositNumber)}",c => c=null),
                         DestructionSetting.Set($"{nameof(InputRequest.Iban)}",c =>c=null),

                    })),
                };
                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                CardNumber = RandomGenerator.StringMaker.GetRandomPodCardNumber(),
                CellPhoneNumber = RandomGenerator.StringMaker.GetMobileNumber(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                Iban = RandomGenerator.StringMaker.GetIban(),
                PersonCode = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
