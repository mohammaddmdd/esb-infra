namespace Mediator.Post.AccuratePosition.Models.SubModels
{
    public class ResponseResult
    {
        public int? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public decimal? Lat { get; set; }

        public decimal? Lon { get; set; }
    }

    public class EsbResult
    {
        public int? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public decimal? Lat { get; set; }

        public decimal? Lon { get; set; }

        public static EsbResult Set(ResponseResult responseResult)
        { 
            if(responseResult is null) return null;

            return new EsbResult
            {
                ErrorCode = responseResult.ErrorCode,
                ErrorMessage = responseResult.ErrorMessage,
                Lat = responseResult.Lat,
                Lon = responseResult.Lon,
            };
        }
    }
}
