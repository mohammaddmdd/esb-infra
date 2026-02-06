using Mediator.Pol.PolAcmt024.Shared;

namespace Mediator.Pol.PolAcmt024.Models;

public class OutputRequest
{
    public static Dictionary<string, string> Create(InputRequest inputRequest, string username, string password)
    {
        var outputRequest = new Dictionary<string, string>()
        {
            { "serviceName",MediatorConst.ServiceName },
            { "userName",username },
            { "password",password },
            { "messageIdentification",inputRequest?.IdVrfctnRpt?.Assgnmt?.MsgId?.Trim()},
            { "creationDateTime",inputRequest?.IdVrfctnRpt?.Assgnmt?.CreDtTm?.Trim()},
            { "senderBIC",inputRequest?.IdVrfctnRpt?.Assgnmt?.Assgnr?.Agt?.FinInstnId?.BICFI?.Trim()},
            { "systemName",inputRequest?.IdVrfctnRpt?.Assgnmt?.Assgnr?.Agt?.FinInstnId?.Nm?.Trim()},
            { "receiverBIC",inputRequest?.IdVrfctnRpt?.Assgnmt?.Assgne?.Agt?.FinInstnId?.BICFI?.Trim()},
            { "receiverBankName",inputRequest?.IdVrfctnRpt?.Assgnmt?.Assgne?.Agt?.FinInstnId?.Nm?.Trim()},
            { "originalMessageIdentification",inputRequest?.IdVrfctnRpt?.Rpt?.OrgnlId?.Trim()},
            { "verification",inputRequest?.IdVrfctnRpt?.Rpt?.Vrfctn?.Trim()},
            { "rejectionCause",inputRequest?.IdVrfctnRpt?.Rpt?.Rsn?.Prtry?.Trim()},
            { "registrationLink",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.AuthData?.CmpltRegCustLnk?.Trim()},
            { "activationCode",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.AuthData?.ActCd?.Trim()},
            { "errorCode",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.Errors?.Error?.Code?.Trim()},
            { "errorTitle",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.Errors?.Error?.Name?.Trim()},
            { "errorDescription",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.Errors?.Error?.Description?.Trim()},
            { "customerStatus",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.CustomerStatus?.Trim()},
            { "IbanStatus",inputRequest?.IdVrfctnRpt?.SplmtryData?.Envlp?.IbanStatus?.Trim()},
        };
        return outputRequest;
    }
}
