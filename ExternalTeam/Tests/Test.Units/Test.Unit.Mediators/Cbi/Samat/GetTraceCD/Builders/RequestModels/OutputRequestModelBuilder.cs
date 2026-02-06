using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.RequestModels
{
    public class OutputRequestModelBuilder
    {
        public static string Create(InputRequestTest inputRequest, bool isNew)
        {
            string sendingXml;
            if (isNew)
            {
                sendingXml =
                   $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">                    
                        <soapenv:Header/>
                        <soapenv:Body>
                            <tem:GetTashilat_TraceCD>
                                <tem:bankCode>{inputRequest.bankCode}</tem:bankCode>
                                <tem:shobeCode>{inputRequest.shobeCode}</tem:shobeCode>
                                <tem:customer>
                                <sam:CustomerType>{inputRequest.customer.CustomerType}</sam:CustomerType>
                                <sam:LegalId>{inputRequest.customer.LegalId}</sam:LegalId>
                                <sam:NationalCd>{inputRequest.customer.NationalCd}</sam:NationalCd>
                                <sam:Sex>{inputRequest.customer.Sex}</sam:Sex>
                                <sam:ShahabCd>{inputRequest.customer.ShahabCd}</sam:ShahabCd>                                
                                </tem:customer>
                                <tem:exceptionFlag>{inputRequest.exceptionFlag}</tem:exceptionFlag>
                                <tem:maliat_EstNo>{inputRequest.maliatEstNo}</tem:maliat_EstNo>
                                <tem:orginalAmount>{inputRequest.orginalAmount}</tem:orginalAmount>
                                <tem:nerkhArz>{inputRequest.nerkhArz}</tem:nerkhArz>
                            </tem:GetTashilat_TraceCD>
                        </soapenv:Body>
                    </soapenv:Envelope>";
            }
            else
            {
                sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                        <soapenv:Header/>
                        <soapenv:Body>
                            <tem:GetTraceCD>
                                <tem:bankCode>{inputRequest.bankCode}</tem:bankCode>
                                <tem:shobeCode>{inputRequest.shobeCode}</tem:shobeCode>
                                <tem:customer>
                                <sam:CustomerType>{inputRequest.customer.CustomerType}</sam:CustomerType>
                                <sam:LegalId>{inputRequest.customer.LegalId}</sam:LegalId>
                                <sam:NationalCd>{inputRequest.customer.NationalCd}</sam:NationalCd>
                                <sam:Sex>{inputRequest.customer.Sex}</sam:Sex>
                                <sam:ShahabCd>{inputRequest.customer.ShahabCd}</sam:ShahabCd>                                
                                </tem:customer>
                                <tem:exceptionFlag>{inputRequest.exceptionFlag}</tem:exceptionFlag>
                                <tem:maliat_EstNo>{inputRequest.maliatEstNo}</tem:maliat_EstNo>
                                <tem:orginalAmount>{inputRequest.orginalAmount}</tem:orginalAmount>
                                <tem:nerkhArz>{inputRequest.nerkhArz}</tem:nerkhArz>
                            </tem:GetTraceCD>
                        </soapenv:Body>
                    </soapenv:Envelope>";
            }
            return sendingXml;
        }
    }
}
