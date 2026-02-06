using Mediator.Ex.PodIpg.HandShake.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.RequestModelBuilder
{
    public class RedisTokenModelBuilder
    {
        public static RedisData ValidModel { get; }
        static RedisTokenModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static RedisData BuildValidModel()
        {
            return new RedisData()
            {
                Response = Result.Set(new Message() { RsCode = 1 }, BaseResponseModelBuilder.BuildSuccessModel()) 
            };
        }
    }
}
