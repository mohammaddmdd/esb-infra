using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.ResponseModels
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidOldData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = MakeOldSuccessModel()
                };
            }
        }

        public InputTest OutFlowValidNewData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = MakeNewSuccessModel()
                };
            }
        }        

        private static string MakeOldSuccessModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                          <s:Body>
                                <GetTraceCDResponse xmlns=""http://tempuri.org/"">
                                    <GetTraceCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                        <a:Errors/>
                                        <a:HasError>false</a:HasError>
                                        <a:ReturnValue>{RandomGenerator.StringMaker.GetNumeric(15)}</a:ReturnValue>
                                    </GetTraceCDResult>
                                </GetTraceCDResponse>
                            </s:Body>
                        </s:Envelope>";
        }

        private static string MakeNewSuccessModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                          <s:Body>
                                <GetTashilat_TraceCDResponse xmlns=""http://tempuri.org/"">
                                    <GetTashilat_TraceCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                        <a:Errors/>
                                        <a:HasError>false</a:HasError>
                                        <a:ReturnValue>{RandomGenerator.StringMaker.GetNumeric(15)}</a:ReturnValue>
                                    </GetTashilat_TraceCDResult>
                                </GetTashilat_TraceCDResponse>
                            </s:Body>
                        </s:Envelope>";
        }
    }
}
