using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Threading;

namespace Mediator.BrGateWS.GetStatementByDateTime
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {


        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
    <S:Header><WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMgAhd2VibG9naWMuYXBwLlN0YXRlbWVudEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA0MjcuMTU3ACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkyMC4zMjYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAA</WorkContext></S:Header>
    <S:Body>
        <ns0:getStatementByDateTimeResponse xmlns:ns0=""http://ws/"">
            <return>
                <accountNumber>1.10.6364.1</accountNumber>
                <acquireCode></acquireCode>
                <acquireName></acquireName>
                <acquirerImd></acquirerImd>
                <balanceAmount>90168243675</balanceAmount>
                <bed>300</bed>
                <bes></bes>
                <cardNumber></cardNumber>
                <coreDate>13980515</coreDate>
                <coreTime>111813</coreTime>
                <docNumber>0.0.0.0:8080$1581_1565073961811_99990002_10.20.12.70_995</docNumber>
                <gateSequence></gateSequence>
                <gateType></gateType>
                <id>0</id>
                <operatorCode>18512394847</operatorCode>
                <optionalDescription></optionalDescription>
                <pursuitNumber>0.0.0.0:8080$1581_1565073961811_99990002_10.20.12.70_995</pursuitNumber>
                <rrn></rrn>
                <sideAccountNumber></sideAccountNumber>
                <sideCardNumber></sideCardNumber>
                <sideImd></sideImd>
                <sideName></sideName>
                <sideNationalCode></sideNationalCode>
                <terminalNumber></terminalNumber>
                <transactionDate>13980515</transactionDate>
                <transactionDescriptionCode>VARIZ</transactionDescriptionCode>
                <transactionTime>111813</transactionTime>
            </return>
            <return>
                <accountNumber>1.10.6364.1</accountNumber>
                <acquireCode></acquireCode>
                <acquireName></acquireName>
                <acquirerImd></acquirerImd>
                <balanceAmount>90168243975</balanceAmount>
                <bed>2000</bed>
                <bes></bes>
                <cardNumber></cardNumber>
                <coreDate>13980515</coreDate>
                <coreTime>105054</coreTime>
                <docNumber>0.0.0.0:8080$1505_1565072323795_99990002_10.20.12.70_995</docNumber>
                <gateSequence></gateSequence>
                <gateType></gateType>
                <id>0</id>
                <operatorCode>18512381440</operatorCode>
                <optionalDescription></optionalDescription>
                <pursuitNumber>0.0.0.0:8080$1505_1565072323795_99990002_10.20.12.70_995</pursuitNumber>
                <rrn></rrn>
                <sideAccountNumber></sideAccountNumber>
                <sideCardNumber></sideCardNumber>
                <sideImd></sideImd>
                <sideName></sideName>
                <sideNationalCode></sideNationalCode>
                <terminalNumber></terminalNumber>
                <transactionDate>13980515</transactionDate>
                <transactionDescriptionCode>VARIZ</transactionDescriptionCode>
                <transactionTime>105054</transactionTime>
            </return>
            <return>
                <accountNumber>1.10.6364.1</accountNumber>
                <acquireCode></acquireCode>
                <acquireName></acquireName>
                <acquirerImd></acquirerImd>
                <balanceAmount>90168245975</balanceAmount>
                <bed>1000</bed>
                <bes></bes>
                <cardNumber></cardNumber>
                <coreDate>13980515</coreDate>
                <coreTime>103413</coreTime>
                <docNumber>0.0.0.0:8080$1477_1565071321807_99990002_10.20.12.70_995</docNumber>
                <gateSequence></gateSequence>
                <gateType></gateType>
                <id>0</id>
                <operatorCode>18512371224</operatorCode>
                <optionalDescription></optionalDescription>
                <pursuitNumber>0.0.0.0:8080$1477_1565071321807_99990002_10.20.12.70_995</pursuitNumber>
                <rrn></rrn>
                <sideAccountNumber></sideAccountNumber>
                <sideCardNumber></sideCardNumber>
                <sideImd></sideImd>
                <sideName></sideName>
                <sideNationalCode></sideNationalCode>
                <terminalNumber></terminalNumber>
                <transactionDate>13980515</transactionDate>
                <transactionDescriptionCode>VARIZ</transactionDescriptionCode>
                <transactionTime>103413</transactionTime>
            </return>
        </ns0:getStatementByDateTimeResponse>
    </S:Body>
</S:Envelope>";
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }
    }
}
