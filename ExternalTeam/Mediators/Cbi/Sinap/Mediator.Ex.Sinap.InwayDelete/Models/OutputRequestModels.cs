namespace Mediator.Ex.Sinap.InwayDelete.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var sinapXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <tem:InwayDelete>
                                        <tem:trackingCode>{inputRequest.TrackingCode}</tem:trackingCode>
                                    </tem:InwayDelete>
                                </soapenv:Body>
                               </soapenv:Envelope>";

            return sinapXml;
        }
    }
}
