namespace Mediator.Ex.Sinap.InwayInfo.Models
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
                                    <tem:InwayGet>
                                            <tem:trackingCode>{inputRequest.TrackingCode}</tem:trackingCode>
                                    </tem:InwayGet>
                                </soapenv:Body>
                               </soapenv:Envelope>";

            return sinapXml;
        }
    }
}
