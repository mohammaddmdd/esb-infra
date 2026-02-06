namespace Mediator.Ex.Sinap.InwayReceive.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var sinapXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sin=""http://schemas.datacontract.org/2004/07/SinapProject.Model"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <tem:InwayReceive>
                                        <tem:inwayReceipt>
                                            <sin:ReceivingDate>{inputRequest.ReceivingDate}</sin:ReceivingDate>
                                            <sin:TrackingCode>{inputRequest.TrackingCode}</sin:TrackingCode>
                                        </tem:inwayReceipt>
                                    </tem:InwayReceive>
                                </soapenv:Body>
                               </soapenv:Envelope>";

            return sinapXml;
        }
    }
}
