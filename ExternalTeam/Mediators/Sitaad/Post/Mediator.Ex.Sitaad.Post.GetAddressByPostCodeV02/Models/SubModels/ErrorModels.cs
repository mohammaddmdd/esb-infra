namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class ErrorModel
    {
        public long? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public static ErrorModel Create(ResponseError responseErrors)
        {
            if (responseErrors is null)
                return null;

            return new ErrorModel
            {
                ErrorCode = responseErrors.ErrorCode,
                ErrorMessage = responseErrors.ErrorMessage,
            };
        }
    }
}
