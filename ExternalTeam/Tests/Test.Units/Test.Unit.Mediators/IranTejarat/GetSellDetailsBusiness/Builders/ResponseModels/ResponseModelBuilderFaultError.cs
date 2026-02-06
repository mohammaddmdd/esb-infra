using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.ResponseModels
{
    public class ResponseModelBuilderFaultError
    {
        public InputTest OutFlowFaultError
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildFaultError()
                };
            }
        }

        #region PrivateMethods

        private static string BuildFaultError()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <s:Fault>
                                <faultcode xmlns:a=""http://schemas.microsoft.com/net/2005/12/windowscommunicationfoundation/dispatcher"">a:DeserializationFailed</faultcode>
                                <faultstring xml:lang=""en-US"">The formatter threw an exception while trying to deserialize the message: There was an error while trying to deserialize parameter http://tempuri.org/:sellTRDId. The InnerException message was 'There was an error deserializing the object of type System.Nullable`1[[System.Int64, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]. The value '' cannot be parsed as the type 'Int64'.'.  Please see InnerException for more details.</faultstring>
                            </s:Fault>
                        </s:Body>
                    </s:Envelope>";
        }

        #endregion
    }
}
