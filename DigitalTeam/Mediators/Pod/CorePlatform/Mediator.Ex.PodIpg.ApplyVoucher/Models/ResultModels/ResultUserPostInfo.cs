using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultUserPostInfo
    {
        public long? PostId { get; set; }

        public bool? Liked { get; set; }

        public bool? Disliked { get; set; }

        public bool? Favorite { get; set; }

        internal static ResultUserPostInfo Create(ResponseUserPostInfoSrv data)
        {
            if (data == null)
                return null;
            return new ResultUserPostInfo()
            {
                PostId = data.PostId,
                Liked = data.Liked,
                Favorite = data.Favorite,
                Disliked=data.Disliked,
            };
        }
    }
}
