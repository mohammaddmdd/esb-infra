namespace Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels
{
    public class ProviderError
    {
        public string ProviderErrorDesc { get; set; }

        public string ProviderErrorCode { get; set; }

        public static ProviderError Set(Error error)
        {
            if (error is null)
                return null;

            return new ProviderError
            {
                ProviderErrorCode = error.ErrorCd,
                ProviderErrorDesc = error.ErrorDsc
            };
        }
    }
}
