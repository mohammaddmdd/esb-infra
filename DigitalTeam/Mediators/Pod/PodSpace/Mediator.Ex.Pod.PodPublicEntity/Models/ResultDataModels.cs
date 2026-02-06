using Mediator.Ex.Pod.PodPublicEntity.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class ResultData
    {
        public string Reference { get; set; }
    }
    public class SuccessResultData : ResultData
    {
        public string Hash { get; set; }

        public Entity Entity { get; set; }

        public string EntityType { get; set; }

        public string Type { get; set; }

        public string Level { get; set; }

        public string Expiration { get; set; }

        public User Creator { get; set; }

        public string Created { get; set; }

        public string Updated { get; set; }

        internal static SuccessResultData Set(Response response)
        {
            return new SuccessResultData
            {
                Reference = response.Reference,
                Hash = response.Result.Hash,
                Entity = Entity.Set(response.Result.Entity),
                EntityType = response.Result.EntityType,
                Type = response.Result.Type,
                Level = response.Result.Level,
                Expiration = new PersianDateTimeHelper(response.Result.Expiration.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                Creator = User.Set(response.Result.Creator),
                Created = new PersianDateTimeHelper(response.Result.Created.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                Updated = new PersianDateTimeHelper(response.Result.Updated.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff")
            };
        }
    }
    public class FailedResultData : ResultData
    {
        public static ResultData Set(string reference)
        {
            return new FailedResultData
            {
                Reference = reference
            };
        }
    }
}
