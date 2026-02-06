namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <tem:GetCustomerInfoByIDNoOnlyVC>
                         <tem:PIDNo>{inputRequest.PIDNO}</tem:PIDNo>
                      </tem:GetCustomerInfoByIDNoOnlyVC>
                   </soapenv:Body>
                </soapenv:Envelope>";
        }
    }
}
