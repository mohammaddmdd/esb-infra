using Mediator.Ex.Pod.PodPublicEntity.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class Entity
    {
        public string Hash { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public string ParentHash { get; set; }

        public User Owner { get; set; }

        public User Uploader { get; set; }

        public string[] Attributes { get; set; }

        public string Created { get; set; }

        public string Updated { get; set; }

        public string Extension { get; set; }

        public long? Size { get; set; }

        public long? PostId { get; set; }

        public long? Version { get; set; }

        public string Thumbnail { get; set; }

        internal static Entity Set(EntityResponse entity)
        {
            if (entity == null)
                return null;

            return new Entity
            {
                Hash = entity.Hash,
                Name = entity.Name,
                Type = entity.Type,
                ParentHash = entity.ParentHash,
                Owner = User.Set(entity.Owner),
                Uploader = User.Set(entity.Uploader),
                Attributes = entity.Attributes,
                Created = new PersianDateTimeHelper(entity.Created.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                Updated = new PersianDateTimeHelper(entity.Updated.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                Extension = entity.Extension,
                Size = entity.Size.GetValueOrDefault(0) ,
                PostId = entity.PostId.GetValueOrDefault(0),
                Version = entity.Version.GetValueOrDefault(0),
                Thumbnail = entity.Thumbnail
            };
        }
    }
}
