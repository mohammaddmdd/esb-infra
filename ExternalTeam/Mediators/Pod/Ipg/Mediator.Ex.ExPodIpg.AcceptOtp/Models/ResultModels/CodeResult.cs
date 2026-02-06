namespace Mediator.Ex.PodIpg.AcceptOtp.Models.ResultModels
{
    public class CodeResult
    {
        public string Code { get; set; }

        public string DeviceUid { get; set; }

        internal static CodeResult Set(Response response)
        {
            if (string.IsNullOrEmpty(response.Code) && !string.IsNullOrEmpty(response.AccessToken))
                return null;

            return new CodeResult
            {
                Code = response.Code,
                DeviceUid = response.DeviceUid
            };
        }
    }
}
