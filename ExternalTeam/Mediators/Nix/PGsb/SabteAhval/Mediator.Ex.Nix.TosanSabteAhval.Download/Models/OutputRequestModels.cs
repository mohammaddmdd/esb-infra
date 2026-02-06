
namespace Mediator.Ex.Nix.TosanSabteAhval.Download.Models
{
    public class OutputRequest
    {
        public static string Create(string username, string password)
        {
            var xmlRequest = $@"<Envelope xmlns='http://schemas.xmlsoap.org/soap/envelope/'>
                                <Body>
                                <download xmlns='http://web'>
                                <string>{username}</string>
                                <string0>{password}</string0>
                                </download>
                                </Body>
                                </Envelope>";

            return xmlRequest;
        }
    }
}
