using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResultModelBuilder;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.RequestModelBuilder
{
    public class RedisTokenModelBuilder
    {
        public static ResultTest ValidModel { get; }

        static RedisTokenModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static ResultTest BuildValidModel()
        {
            return ResultTest.Set(new Message()
            { RsCode = RsCodeResource.SuccessResult.ToSafeInt(), FaMessage = "عمليات با موفقيت انجام شد" }, BaseResponseModelBuilder.ValidSuccessModel);
        }
    }
}