

namespace Mediator.Pol.PolPain001.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var outputRequest = new Dictionary<string, string>()
            {
                { "serviceName", "pain001"},
                { "userName", username },
                { "password", password },
                { "messageIdentification", inputRequest?.CstmrCdtTrfInitn?.GrpHdr?.MsgId },
                { "creationDateTime", inputRequest?.CstmrCdtTrfInitn?.GrpHdr?.CreDtTm },
                { "authorisation", inputRequest?.CstmrCdtTrfInitn?.GrpHdr?.Authstn?.Cd },
                { "numberOfTransaction", inputRequest?.CstmrCdtTrfInitn?.GrpHdr?.NbOfTxs },
                { "initiatingParty", inputRequest?.CstmrCdtTrfInitn?.GrpHdr?.InitgPty?.Nm },
                { "initiatingService", inputRequest?.CstmrCdtTrfInitn?.GrpHdr?.InitnSrc?.Nm },
                { "paymentInformationId", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.PmtInfId },
                { "paymentMethod",inputRequest?.CstmrCdtTrfInitn?.PmtInf?.PmtMtd },
                { "requestedExecutionDate", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.ReqdExctnDt?.Dt },
                { "debtorName", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.Dbtr?.Nm },
                { "debtorPrivateId",inputRequest?.CstmrCdtTrfInitn?.PmtInf?.Dbtr?.Id?.PrvtId?.Othr?.Id },
                { "debtorIBAN", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.DbtrAcct?.Id?.IBAN },
                { "debtorBIC", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.DbtrAgt?.FinInstnId?.BICFI },
                { "debtorPostalCode", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.Dbtr?.PstlAdr?.PstCd },
                { "debtorPostalAddress", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.Dbtr?.PstlAdr?.AdrLine },
                { "instructionIdentification", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.PmtId?.InstrId },
                { "endToEndIdentification", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.PmtId?.EndToEndId },
                { "amount", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.Amt?.InstdAmt?.Text },
                { "creditorBIC", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.CdtrAgt?.FinInstnId?.BICFI },
                { "creditorName", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.Cdtr?.Nm },
                { "creditorIBAN", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.CdtrAcct?.Id?.IBAN },
                { "creditorPrivateId", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.Cdtr?.Id?.PrvtId?.Othr?.Id },
                { "purposeCode", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.Purp?.Cd },
                { "remittanceInformation", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.RmtInf?.Ustrd },
                { "trackId", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.SplmtryData?.Envlp?.Any?.Authorization?.TrackId },
                { "authorizationMethod", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.SplmtryData?.Envlp?.Any?.Authorization?.Method },
                { "authorizationValue", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.SplmtryData?.Envlp?.Any?.Authorization?.Value },
                { "settlementType", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.SplmtryData?.Envlp?.Any?.SettlementType },
                { "licenseNumber", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.SplmtryData?.Envlp?.Any?.MandateInfo?.MndtId },
                { "licenseRequestNumber", inputRequest?.CstmrCdtTrfInitn?.PmtInf?.CdtTrfTxInf?.SplmtryData?.Envlp?.Any?.MandateInfo?.MndtReqNb },
            };

            return outputRequest;
        }
    }
}
