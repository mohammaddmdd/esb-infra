using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.ResponseModels
{
    public class ResponseModelBuilderFailed
    {
        public InputTest OutFlowInValidOldData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = MakeOldFailedModel()
                };
            }
        }

        public InputTest OutFlowInValidNewData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = MakeNewFailedModel()
                };
            }
        }

        private static string MakeOldFailedModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body> 
                             <GetTraceCDResponse xmlns =""http://tempuri.org/"">  
                                  <GetTraceCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                        <a:Errors>        
                                            <a:Error>         
                                                <a:ErrorCd>11</a:ErrorCd>              
                                                <a:ErrorDsc>Sex</a:ErrorDsc>                   
                                            </a:Error>                    
                                        </a:Errors>                     
                                        <a:HasError>true</a:HasError>                          
                                        <a:ReturnValue i:nil=""true""/>                           
                                    </GetTraceCDResult>                           
                                </GetTraceCDResponse>                           
                            </s:Body>
                        </s:Envelope>";
        }

        private static string MakeNewFailedModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body> 
                            <GetTashilat_TraceCDResponse xmlns=""http://tempuri.org/"">  
                                <GetTashilat_TraceCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                    <a:Errors>        
                                        <a:Error>         
                                            <a:ErrorCd>11</a:ErrorCd>              
                                            <a:ErrorDsc>Sex</a:ErrorDsc>                   
                                        </a:Error>                    
                                    </a:Errors>                     
                                    <a:HasError>true</a:HasError>                          
                                    <a:ReturnValue i:nil=""true""/>                           
                                </GetTashilat_TraceCDResult>                           
                            </GetTashilat_TraceCDResponse>                           
                        </s:Body>
                     </s:Envelope>";
        }
    }
}
