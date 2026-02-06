namespace Mediator.Ex.Nix.TosanSabteAhval.DeathInquiryUpload.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest,string sabteAhvalDeathUserName,string sabteAhvalDeathPassword)
        {
            var request = $@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
                    <Body>
                    <upload xmlns='http://web'>
                    <string>{sabteAhvalDeathUserName}</string>
                    <string0>{sabteAhvalDeathPassword}</string0>
                    <transferInfo>
                    <filename>{inputRequest.FileName}</filename>
                    <index>{inputRequest.index}</index>
                    <data>{inputRequest.Data}</data>
                    <errMsg/>
                    </transferInfo>
                    </upload>
                    </Body>
                    </Envelope>";

            return request;
        }
    }
}
