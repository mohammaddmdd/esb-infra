namespace Mediator.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string userName, string password, string keyhanUserId, string keyhanSerialKey)
        {
            if (inputRequest is null) return null;

            var sabtAhvalRequest = $@"<Envelope xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                                        <Body>
                                            <getImage6 xmlns=""http://est"">
                                                <arg0 xmlns="""">{userName}</arg0>
                                                <arg1 xmlns="""">{password}</arg1>
                                                <arg2 xmlns="""">{keyhanUserId}</arg2>
                                                <arg3 xmlns="""">{keyhanSerialKey}</arg3>
                                                <!-- Optional -->
                                                <arg4 xmlns="""">
                                                    <birthDate></birthDate>
                                                    <cardSeriSerial></cardSeriSerial>
                                                    <family></family>
                                                    <fatherName></fatherName>
                                                    <gender></gender>
                                                    <name></name>
                                                    <nin>{inputRequest.NationalId}</nin>
                                                    <officeCode></officeCode>
                                                    <shenasnameIssueDate></shenasnameIssueDate>
                                                    <shenasnameNo></shenasnameNo>
                                                    <shenasnameSeri>{inputRequest.ShenasnamehSeri}</shenasnameSeri>
                                                    <shenasnameSerial>{inputRequest.ShenasnamehSerial}</shenasnameSerial>
                                                </arg4>
                                            </getImage6>
                                        </Body>
                                      </Envelope>";

            return sabtAhvalRequest;
        }
    }    
}
