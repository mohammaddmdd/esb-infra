namespace Mediator.Samat.GetTraceCD.Models;

public class OutputRequest
{
    public static string CreateV2(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return string.Empty;

        return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                    	<soapenv:Header/>
                    	<soapenv:Body>
                    		<tem:GetTashilat_TraceCD>
                    			{(!string.IsNullOrWhiteSpace(inputRequest.bankCode) ? $@"<tem:bankCode>{inputRequest.bankCode}</tem:bankCode>" : string.Empty)}
                                {(!string.IsNullOrWhiteSpace(inputRequest.shobeCode) ? $@"<tem:shobeCode>{inputRequest.shobeCode}</tem:shobeCode>" : string.Empty)}
                                {(inputRequest.customer != null
                            ? $@"<tem:customer>
                                        {(!string.IsNullOrWhiteSpace(inputRequest.customer.CustomerType) ? $@"<sam:CustomerType>{inputRequest.customer.CustomerType}</sam:CustomerType>" : string.Empty)}
                                        {(!string.IsNullOrWhiteSpace(inputRequest.customer.LegalId) ? $@"<sam:LegalId>{inputRequest.customer.LegalId}</sam:LegalId>" : string.Empty)}
                                        {(!string.IsNullOrWhiteSpace(inputRequest.customer.NationalCd) ? $@"<sam:NationalCd>{inputRequest.customer.NationalCd}</sam:NationalCd>" : string.Empty)}
                                        {(!string.IsNullOrWhiteSpace(inputRequest.customer.Sex) ? $@"<sam:Sex>{inputRequest.customer.Sex}</sam:Sex>" : string.Empty)}
                                        {(!string.IsNullOrWhiteSpace(inputRequest.customer.ShahabCd) ? $@"<sam:ShahabCd>{inputRequest.customer.ShahabCd}</sam:ShahabCd>" : string.Empty)}
                    			     </tem:customer>"
                            : string.Empty
                            )}
                    			{(!string.IsNullOrWhiteSpace(inputRequest.exceptionFlag) ? $@"<tem:exceptionFlag>{inputRequest.exceptionFlag}</tem:exceptionFlag>" : string.Empty)}
                                {(!string.IsNullOrWhiteSpace(inputRequest.maliatEstNo) ? $@"<tem:maliat_EstNo>{inputRequest.maliatEstNo}</tem:maliat_EstNo>" : string.Empty)}
                                {(!string.IsNullOrWhiteSpace(inputRequest.orginalAmount) ? $@"<tem:orginalAmount>{inputRequest.orginalAmount}</tem:orginalAmount>" : string.Empty)}
                                {(!string.IsNullOrWhiteSpace(inputRequest.nerkhArz) ? $@"<tem:ShahabCd>{inputRequest.nerkhArz}</tem:nerkhArz>" : string.Empty)}
                    		</tem:GetTashilat_TraceCD>
                    	</soapenv:Body>
                    </soapenv:Envelope>";
    }

    public static string CreateV3(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return string.Empty;

        return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">	
                        <soapenv:Header/>
                        	<soapenv:Body>
                        		<tem:GetTashilat_TraceCD>
                        			<tem:traceCD>
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.bankCode) ? $@"<sam:BankCode>{inputRequest.bankCode}</sam:BankCode>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.exceptionFlag) ? $@"<sam:ExceptionFlag>{inputRequest.exceptionFlag}</sam:ExceptionFlag>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.ghrType) ? $@"<sam:GhrType>{inputRequest.ghrType}</sam:GhrType>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.maliatEstNo) ? $@"<sam:Maliat_EstNo>{inputRequest.maliatEstNo}</sam:Maliat_EstNo>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.nerkhArz) ? $@"<sam:NerkhArz>{inputRequest.nerkhArz}</sam:NerkhArz>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.oldContractNum) ? $@"<sam:OldContractNum>{inputRequest.oldContractNum}</sam:OldContractNum>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.orginalAmount) ? $@"<sam:OrginalAmount>{inputRequest.orginalAmount}</sam:OrginalAmount>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.receiveGoal) ? $@"<sam:ReceiveGoal>{inputRequest.receiveGoal}</sam:ReceiveGoal>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.shobeCode) ? $@"<sam:ShobeCode>{inputRequest.shobeCode}</sam:ShobeCode>" : string.Empty)}
                    			        {(!string.IsNullOrWhiteSpace(inputRequest.tpRequest) ? $@"<sam:TpRequest>{inputRequest.tpRequest}</sam:TpRequest>" : string.Empty)}
                        			</tem:traceCD>
                                    {(inputRequest.customer != null
                                ? $@"<tem:customer>
                                          {(!string.IsNullOrWhiteSpace(inputRequest.customer.CustomerType) ? $@"<sam:CustomerType>{inputRequest.customer.CustomerType}</sam:CustomerType>" : string.Empty)}
                                          {(!string.IsNullOrWhiteSpace(inputRequest.customer.LegalId) ? $@"<sam:LegalId>{inputRequest.customer.LegalId}</sam:LegalId>" : string.Empty)}
                                          {(!string.IsNullOrWhiteSpace(inputRequest.customer.NationalCd) ? $@"<sam:NationalCd>{inputRequest.customer.NationalCd}</sam:NationalCd>" : string.Empty)}
                                          {(!string.IsNullOrWhiteSpace(inputRequest.customer.Sex) ? $@"<sam:Sex>{inputRequest.customer.Sex}</sam:Sex>" : string.Empty)}
                                          {(!string.IsNullOrWhiteSpace(inputRequest.customer.ShahabCd) ? $@"<sam:ShahabCd>{inputRequest.customer.ShahabCd}</sam:ShahabCd>" : string.Empty)}
                        			    </tem:customer>"
                                : string.Empty
                                )}
                        		</tem:GetTashilat_TraceCD>
                        	</soapenv:Body>
                        </soapenv:Envelope>";
    }
}
