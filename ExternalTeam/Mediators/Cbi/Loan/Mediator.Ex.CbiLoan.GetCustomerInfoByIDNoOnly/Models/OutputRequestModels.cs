namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnly.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest input)
        {
            return 
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <tem:GetCustomerInfoByIDNoOnly>
                         <tem:IDNo>{input.IDNo}</tem:IDNo>
                      </tem:GetCustomerInfoByIDNoOnly>
                   </soapenv:Body>
                </soapenv:Envelope>";
        }
    }
}
