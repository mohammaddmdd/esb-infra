using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Sayah.ChangeAccount.Models;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.ResponseModels
{
    internal class ResponseModelBuilderFailed
    {
        public InputTest OutFlowInValidDataParam
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.WrongInputParameters.ToInt() },
                    RequestBody = BuildInValidSamatIdModel(),
                    ExtraData = new string[] { nameof(InputRequest.SamatId) }
                };
            }
        }
       

        public static TheoryData<InputTest> OutFlowBadResponse
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        RequestBody = string.Empty
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        RequestBody =null
                    },
                     new InputTest()
                     {
                         RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                         RequestBody = BuildInValidHasErrorReturnValueModel()
                     }
                };
                return theoryData;
            }
        }


        #region PrivateMethods

        private string BuildInValidSamatIdModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <ChangeAccountResponse xmlns=""http://tempuri.org/"">
                                <ChangeAccountResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors>
                                        <a:Error>
                                            <a:ErrorCd>11</a:ErrorCd>
                                            <a:ErrorDsc>SamatId</a:ErrorDsc>
                                        </a:Error>
                                    </a:Errors>
                                    <a:HasError>true</a:HasError>
                                    <a:ReturnValue>false</a:ReturnValue>
                                </ChangeAccountResult>
                            </ChangeAccountResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildInValidHasErrorReturnValueModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <ChangeAccountResponse xmlns=""http://tempuri.org/"">
                                <ChangeAccountResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors></a:Errors>
                                    <a:HasError>false</a:HasError>
                                    <a:ReturnValue>false</a:ReturnValue>
                                </ChangeAccountResult>
                            </ChangeAccountResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        #endregion
    }
}
