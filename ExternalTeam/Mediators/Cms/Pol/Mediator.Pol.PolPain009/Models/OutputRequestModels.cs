using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pol.PolPain009.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var outputRequest = new Dictionary<string, string>()
            {
                { "serviceName", "pain009"},
                { "userName", username },
                { "password", password },
                { "messageIdentification", inputRequest.MndtInitnReq?.GrpHdr?.MsgId},
                { "creationDateTime", inputRequest.MndtInitnReq?.GrpHdr?.CreDtTm },
                { "authorizationLabel", inputRequest.MndtInitnReq?.GrpHdr?.Authstn?.Cd },
                { "requestId", inputRequest.MndtInitnReq?.Mndt?.MndtReqId },
                { "type", inputRequest.MndtInitnReq?.Mndt?.Tp?.SvcLvl?.Prtry },
                { "seqTP",inputRequest.MndtInitnReq?.Mndt?.Ocrncs?.SeqTp },
                { "debitFrequency",inputRequest.MndtInitnReq?.Mndt?.Ocrncs?.Frqcy?.Prd?.Tp },
                { "countPerFrequency", inputRequest.MndtInitnReq?.Mndt?.Ocrncs?.Frqcy?.Prd?.CntPerPrd },
                { "startDate", inputRequest.MndtInitnReq?.Mndt?.Ocrncs?.Drtn?.FrDt },
                { "endDate", inputRequest.MndtInitnReq?.Mndt?.Ocrncs?.Drtn?.ToDt },
                { "maxAmount",inputRequest.MndtInitnReq?.Mndt?.MaxAmt?.Text },
                { "creditorName", inputRequest.MndtInitnReq?.Mndt?.Cdtr?.Nm},
                { "creditorNationalId", inputRequest.MndtInitnReq?.Mndt?.Cdtr?.Id?.OrgId?.Othr?.Id },
                { "creditorIban", inputRequest.MndtInitnReq?.Mndt?.CdtrAcct?.Id?.IBAN },
                { "creditorBankCode", inputRequest.MndtInitnReq?.Mndt?.CdtrAgt?.FinInstnId?.BICFI },
                { "debtorName", inputRequest.MndtInitnReq?.Mndt?.Dbtr?.Nm },
                { "debtorNationalCode", inputRequest.MndtInitnReq?.Mndt?.Dbtr?.Id?.PrvtId?.Othr?.Id },
                { "debtorPhoneNumber", inputRequest.MndtInitnReq?.Mndt?.Dbtr?.CtctDtls?.MobNb },
                { "debtorIban", inputRequest.MndtInitnReq?.Mndt?.DbtrAcct?.Id?.IBAN },
                { "debtorBankCode", inputRequest.MndtInitnReq?.Mndt?.DbtrAgt?.FinInstnId?.BICFI },
                { "certDesc", inputRequest.MndtInitnReq?.Mndt?.RfrdDoc?.Tp?.CdOrPrtry?.Cd },
                { "trackId", inputRequest.MndtInitnReq?.Mndt?.SplmtryData?.Envlp?.Any?.Authorization?.TrackId },
                { "authorizationMethod", inputRequest.MndtInitnReq?.Mndt?.SplmtryData?.Envlp?.Any?.Authorization?.Method },
                { "authorizationValue", inputRequest.MndtInitnReq?.Mndt?.SplmtryData?.Envlp?.Any?.Authorization?.Value },
                { "cancellable", inputRequest.MndtInitnReq?.Mndt?.Cnclble.ToLower() },
                { "suspendable", inputRequest.MndtInitnReq?.Mndt?.SusPndble.ToLower() },
                { "trackable", inputRequest.MndtInitnReq?.Mndt?.TrckgInd.ToLower() },
            };

            return outputRequest;
        }
    }
}
