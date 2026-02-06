namespace Mediator.Post.AccuratePosition.Models.SubModels
{
    public class ResponseError
    {
        public int? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }
    }

    public class EsbError
    {
        public int? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public static EsbError Set(ResponseError responseError)
        {
            if (responseError is null) return null;

            return new EsbError
            {
                ErrorCode = responseError.ErrorCode,
                ErrorMessage = responseError.ErrorMessage,
            };
        }
    }
}
