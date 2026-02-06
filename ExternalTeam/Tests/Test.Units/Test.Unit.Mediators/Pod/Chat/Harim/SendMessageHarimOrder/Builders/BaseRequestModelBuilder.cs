using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Models;

namespace Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Builders
{
    public class BaseRequestModelBuilder
    {
        internal static GenerateOtpResponse ValidOtpModel()
        {
            return new GenerateOtpResponse
            {
                IsSuccess = true,
                Message = "عمليات با موفقيت انجام شد",
                MobileNumber = RandomGenerator.StringMaker.GetNumeric(11),
                Otp = RandomGenerator.StringMaker.Get(),
                OtpTimeout = RandomGenerator.IntegerMaker.Get(0, 10).ToString(),
                RsCode = RsCodeResource.SuccessResult.ToSafeInt()
            };
        }
        internal static GenerateOtpResponse InvalidOtpModel()
        {
            return new GenerateOtpResponse
            {
                IsSuccess = false,
                RsCode = RsCodeResource.NotApproval.ToSafeInt(),
                Message= "اطلاعات کارت وارد شده نامعتبر است"
            };
        }
        internal static InternalPodPublicKeyResponse ValidInternalPodPublicKeyModel()
        {
            return new InternalPodPublicKeyResponse()
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RequestId = RandomGenerator.StringMaker.GetNumeric(10),
                ResultData = GenerateResultData(),
                RsCode = RsCodeResource.SuccessResult.ToSafeInt()

            };
        }

        private static List<InternalEsbResult> GenerateResultData()
        {
            return new List<InternalEsbResult>()
            {
                new InternalEsbResult
                {
                    KeyId=RandomGenerator.StringMaker.GetNumeric(10),
                    PublicKey=RandomGenerator.StringMaker.Get(),
                    UserIdentity=RandomGenerator.StringMaker.GetNumeric(11),
                }
            };
        }
    }
}
