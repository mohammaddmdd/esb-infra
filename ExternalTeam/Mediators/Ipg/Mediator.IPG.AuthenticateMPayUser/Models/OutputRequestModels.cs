namespace Mediator.IPG.AuthenticateMPayUser.Models
{
    public class OutputRequest
    {        
        public static string Create(InputRequest inputRequest)
        { 
            if(inputRequest is null) return null;

            var ipgReq = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                        <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">          
                        <soap:Body>           
                        <AuthenticateMPayUser xmlns=""http://gateway.fanap.co.ir/"">            
                        <code>{inputRequest.Code}</code>            
                        </AuthenticateMPayUser>            
                        </soap:Body>
                        </soap:Envelope>";

            return ipgReq;           
        }
    }
}
