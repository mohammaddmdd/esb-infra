using Newtonsoft.Json;

namespace Mediator.SabteAhval.InquiryPersonByNidBirthDate.Models
{
    
    public class OutputRequest 
    {
        public static string Create(string apiUsername, string apiPassword, string keyhanUserId, string keyhanSerialKey, RequestModel request, long nationalId)
        {
            return  $@"<Envelope xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                                        <Body>
                                            <getEstelam4 xmlns=""http://est"">
                                                <arg0 xmlns="""">{apiUsername}</arg0>
                                                <arg1 xmlns="""">{apiPassword}</arg1>
                                                <arg2 xmlns="""">{keyhanUserId}</arg2>
                                                <arg3 xmlns="""">{keyhanSerialKey}</arg3>                                            
                                                <arg4 xmlns="""">
                                                <birthDate>{request.BirthDate}</birthDate>
                                                <nin>{nationalId}</nin>
                                                </arg4>
                                            </getEstelam4>
                                        </Body>
                                        </Envelope>";

        }
    }
}
