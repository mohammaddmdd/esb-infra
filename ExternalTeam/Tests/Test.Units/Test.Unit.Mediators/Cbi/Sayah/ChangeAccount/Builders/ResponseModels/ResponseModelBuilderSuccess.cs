using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.ResponseModels
{
    internal class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        #region PrivateMethods

        private string BuildValidModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <ChangeAccountResponse xmlns=""http://tempuri.org/"">
                                <ChangeAccountResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors/>
                                    <a:HasError>false</a:HasError>
                                    <a:ReturnValue>true</a:ReturnValue>
                                </ChangeAccountResult>
                            </ChangeAccountResponse>
                        </s:Body>
                    </s:Envelope>";
        }
     
        #endregion
    }
}
