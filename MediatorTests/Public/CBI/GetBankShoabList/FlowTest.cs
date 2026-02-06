using Xunit;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MediatorTests.Public.CBI.GetBankShoabList
{
    public class FlowTest : MediatorInitializer<Mediator.CbiRest.GetBankShoabList.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_SuccessBankShoabList()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.CbiRest.GetBankShoabLis" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var successXml = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetBankShoabListResponse xmlns=""http://tempuri.org/"">
            <GetBankShoabListResult xmlns:a=""http://schemas.datacontract.org/2004/07/BankUnitsService"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <a:ShoabInfo>
                    <a:ActivityType>0</a:ActivityType>
                    <a:ActivityTypeName>ریالی - ارزی</a:ActivityTypeName>
                    <a:Address>خیابان فردوسی، نرسیده به چهارراه استانبول، کوچه بانک مرکزی، پلاک 144</a:Address>
                    <a:CityCD i:nil=""true""/>
                    <a:CityName>تهران</a:CityName>
                    <a:EStateST>0</a:EStateST>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1400/02/29</a:LastModifyDate>
                    <a:LicenseDate>1400/01/31</a:LicenseDate>
                    <a:LicenseNumber> 00/5174888/01</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>سرپرستی کل بانک مرکزی</a:Region>
                    <a:ShobeCode>1001185</a:ShobeCode>
                    <a:ShobeEdghamiCode/>
                    <a:ShobeEdghamiSwiftCode/>
                    <a:ShobeName>معاملات ریالی</a:ShobeName>
                    <a:ShobeOldCode>1185</a:ShobeOldCode>
                    <a:ShobeSwiftCode/>
                    <a:StateCD i:nil=""true""/>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1135931496</a:ZipCode>
                </a:ShoabInfo>
                <a:ShoabInfo>
                    <a:ActivityType>0</a:ActivityType>
                    <a:ActivityTypeName>ریالی - ارزی</a:ActivityTypeName>
                    <a:Address>میرداماد</a:Address>
                    <a:CityCD i:nil=""true""/>
                    <a:CityName>تهران</a:CityName>
                    <a:EStateST>0</a:EStateST>
                    <a:FaxNumber/>
                    <a:LastModifyDate>1400/02/05</a:LastModifyDate>
                    <a:LicenseDate>1400/01/31</a:LicenseDate>
                    <a:LicenseNumber>00/5174888/02</a:LicenseNumber>
                    <a:OpenDate>          </a:OpenDate>
                    <a:PhoneNumber/>
                    <a:Region>سرپرستی کل بانک مرکزی</a:Region>
                    <a:ShobeCode>1099999</a:ShobeCode>
                    <a:ShobeEdghamiCode/>
                    <a:ShobeEdghamiSwiftCode/>
                    <a:ShobeName>واحد ستادی</a:ShobeName>
                    <a:ShobeOldCode>99999</a:ShobeOldCode>
                    <a:ShobeSwiftCode/>
                    <a:StateCD i:nil=""true""/>
                    <a:StateName>تهران</a:StateName>
                    <a:Status>1</a:Status>
                    <a:StatusDescription>دارای مجوز</a:StatusDescription>
                    <a:ZipCode>1549633111</a:ZipCode>
                </a:ShoabInfo>
            </GetBankShoabListResult>
        </GetBankShoabListResponse>
    </s:Body>
</s:Envelope>";


            DispatcherMessage.EndPointResponse = successXml;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InValidData_UnsuccessBankShoabList()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.CbiRest.GetBankShoabLis" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var unsuccessXml = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <s:Fault>
            <faultcode xmlns:a=""http://schemas.microsoft.com/net/2005/12/windowscommunicationfoundation/dispatcher"">a:InternalServiceFault</faultcode>
            <faultstring xml:lang=""en-US"">Error in deserializing body of request message for operation 'GetBankShoabList'. OperationFormatter encountered an invalid Message body. Expected to find node type 'Element' with name 'GetBankShoabList' and namespace 'http://tempuri.org/'. Found node type 'Element' with name 'tem:GetBankShoabLst' and namespace 'http://tempuri.org/'</faultstring>
            <detail>
                <ExceptionDetail xmlns=""http://schemas.datacontract.org/2004/07/System.ServiceModel"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                    <HelpLink i:nil=""true""/>
                    <InnerException>
                        <HelpLink i:nil=""true""/>
                        <InnerException i:nil=""true""/>
                        <Message>OperationFormatter encountered an invalid Message body. Expected to find node type 'Element' with name 'GetBankShoabList' and namespace 'http://tempuri.org/'. Found node type 'Element' with name 'tem:GetBankShoabLst' and namespace 'http://tempuri.org/'</Message>
                        <StackTrace>   at System.ServiceModel.Dispatcher.DataContractSerializerOperationFormatter.DeserializeBody(XmlDictionaryReader reader, MessageVersion version, String action, MessageDescription messageDescription, Object[] parameters, Boolean isRequest)&#xD;
   at System.ServiceModel.Dispatcher.OperationFormatter.DeserializeBodyContents(Message message, Object[] parameters, Boolean isRequest)&#xD;
   at System.ServiceModel.Dispatcher.OperationFormatter.DeserializeRequest(Message message, Object[] parameters)</StackTrace>
                        <Type>System.Runtime.Serialization.SerializationException</Type>
                    </InnerException>
                    <Message>Error in deserializing body of request message for operation 'GetBankShoabList'. OperationFormatter encountered an invalid Message body. Expected to find node type 'Element' with name 'GetBankShoabList' and namespace 'http://tempuri.org/'. Found node type 'Element' with name 'tem:GetBankShoabLst' and namespace 'http://tempuri.org/'</Message>
                    <StackTrace>   at System.ServiceModel.Dispatcher.OperationFormatter.DeserializeRequest(Message message, Object[] parameters)&#xD;
   at System.ServiceModel.Dispatcher.DispatchOperationRuntime.DeserializeInputs(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.DispatchOperationRuntime.InvokeBegin(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.ImmutableDispatchRuntime.ProcessMessage5(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.ImmutableDispatchRuntime.ProcessMessage11(MessageRpc&amp; rpc)&#xD;
   at System.ServiceModel.Dispatcher.MessageRpc.Process(Boolean isOperationContextSet)</StackTrace>
                    <Type>System.ServiceModel.CommunicationException</Type>
                </ExceptionDetail>
            </detail>
        </s:Fault>
    </s:Body>
</s:Envelope>";


            DispatcherMessage.EndPointResponse = unsuccessXml;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
