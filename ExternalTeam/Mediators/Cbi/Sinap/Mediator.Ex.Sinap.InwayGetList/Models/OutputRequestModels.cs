namespace Mediator.Ex.Sinap.InwayGetList.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            
            var sinapXml =  $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sin=""http://schemas.datacontract.org/2004/07/SinapProject.Model"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <tem:InwayGetList>
                                        <tem:inwayParameter>
                                            <sin:Branch>{inputRequest.Branch}</sin:Branch>
                                            <sin:InwayDate>{inputRequest.InwayDate}</sin:InwayDate>
                                            <sin:SendingStatus >{inputRequest.SendingStatus}</sin:SendingStatus>
                                        </tem:inwayParameter>
                                    </tem:InwayGetList>
                                </soapenv:Body>
                               </soapenv:Envelope>";

            return sinapXml;
        }
    }
}
