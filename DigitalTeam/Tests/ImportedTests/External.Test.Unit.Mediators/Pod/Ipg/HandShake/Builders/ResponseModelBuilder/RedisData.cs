using Mediator.Ex.PodIpg.HandShake.Models;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResponseModelBuilder
{
    public class RedisData
    {
        public Result Response { get; set; }
        public static RedisData Set(Result response)
        {
            if (response == null)
                return null;

            return new RedisData
            {
                Response = response
            };
        }
    }
}
