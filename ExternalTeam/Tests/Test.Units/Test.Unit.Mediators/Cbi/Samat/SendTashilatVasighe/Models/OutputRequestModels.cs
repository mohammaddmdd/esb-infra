
namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Models
{
    public class OutputRequestTest
    {
        public static string Create(InputRequestTest input)
        {
            if (input == null)
                return null;

            var samatReq = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                <tem:SendTashilatVasighe>
                                <tem:vasighe>
                                <sam:Amount>{input.Amount}</sam:Amount>
                                <sam:Priority>{input.Priority}</sam:Priority>
                                <sam:RequestNum>{input.RequestNum}</sam:RequestNum>
                                <sam:Type>{input.Type}</sam:Type>
                                </tem:vasighe>
                                </tem:SendTashilatVasighe>
                                </soapenv:Body>
                             </soapenv:Envelope>";
            return samatReq;
        }
    }
}
