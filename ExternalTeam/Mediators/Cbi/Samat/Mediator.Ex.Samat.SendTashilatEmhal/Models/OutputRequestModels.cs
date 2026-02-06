namespace Mediator.Ex.Samat.SendTashilatEmhal.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <tem:SendTashilatEmhal>                         
                         <tem:emhal>                            
                            <sam:ContractType>{inputRequest.ContractType}</sam:ContractType>                            
                            <sam:EmhalAmount>{inputRequest.EmhalAmount}</sam:EmhalAmount>                            
                            <sam:EmhalBase>{inputRequest.EmhalBase}</sam:EmhalBase>                            
                            <sam:EmhalBnft>{inputRequest.EmhalBnft}</sam:EmhalBnft>
                            <sam:EmhalDate>{inputRequest.EmhalDate}</sam:EmhalDate>
                            <sam:EmhalType>{inputRequest.EmhalType}</sam:EmhalType>
                            <sam:EndDate>{inputRequest.EndDate}</sam:EndDate>
                            <sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>
                         </tem:emhal>
                      </tem:SendTashilatEmhal>
                   </soapenv:Body>
                </soapenv:Envelope>";
        }
    }
}
