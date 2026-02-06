using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.SabteAhval.GetPersonImg.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string keyhanUserId, string keyhanSerialKey)
        {
            return $@"<Envelope xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <Body>
                            	<getImageSmart xmlns=""http://est"">
                            		<arg0 xmlns="""">{username}</arg0>
                                    <arg1 xmlns="""">{password}</arg1>
                                    <arg2 xmlns="""">{keyhanUserId}</arg2>
                                    <arg3 xmlns="""">{keyhanSerialKey}</arg3> 
                            		<arg4 xmlns="""">{inputRequest.NationalId.ToSafeLong()}</arg4>
                            		<arg5 xmlns="""">{inputRequest.CardSerial}</arg5>
                            	</getImageSmart>
                            </Body>
                       </Envelope>";
        }
    }
}
