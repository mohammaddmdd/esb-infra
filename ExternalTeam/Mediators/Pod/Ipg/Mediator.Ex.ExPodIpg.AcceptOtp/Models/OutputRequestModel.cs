using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.AcceptOtp.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("otp", inputRequest.Otp)
                                    }
                                 );

            return outputParams;
        }
    }
}
