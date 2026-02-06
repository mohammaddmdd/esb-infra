namespace Mediator.Pol.PolPain007.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest,string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var requestDictionary = new Dictionary<string, string>()
            {
                { "serviceName", "pain007" },
                { "userName", username },
                { "password", password },
                { "messageIdentification", inputRequest.CstmrPmtRvsl?.GrpHdr?.MsgId },
                { "creationDateTime", inputRequest.CstmrPmtRvsl?.GrpHdr?.CreDtTm },
                { "authorisation", inputRequest.CstmrPmtRvsl?.GrpHdr?.Authstn?.Cd },
                { "numberOfTransaction", inputRequest.CstmrPmtRvsl?.GrpHdr?.NbOfTxs },
                { "initiatingParty", inputRequest.CstmrPmtRvsl?.GrpHdr?.InitgPty?.Nm },
                { "endToEndIdentification", inputRequest.CstmrPmtRvsl?.GrpHdr?.InitgPty?.Id?.OrgId?.Othr?.Id },
                
                { "debtorBIC", inputRequest.CstmrPmtRvsl?.GrpHdr?.DbtrAgt?.FinInstnId?.BICFI },
                //{ "debtorNationalCode", inputRequest.CstmrPmtRvsl?.GrpHdr?.DbtrAgt?.FinInstnId?.Nm },
                { "debtorIBAN", inputRequest.CstmrPmtRvsl?.GrpHdr?.DbtrAgt?.FinInstnId?.Othr?.Id },

                //{ "sourceName", inputRequest.CstmrPmtRvsl?.GrpHdr?.DbtrAgt?.FinInstnId?.Othr?.SchmeNm?.Prtry },
                
                { "creditorBIC", inputRequest.CstmrPmtRvsl?.GrpHdr?.CdtrAgt?.FinInstnId?.BICFI },
                { "creditorNationalCode", inputRequest.CstmrPmtRvsl?.GrpHdr?.CdtrAgt?.FinInstnId?.Nm },
                { "creditorIBAN", inputRequest.CstmrPmtRvsl?.GrpHdr?.CdtrAgt?.FinInstnId?.Othr?.Id },

                { "originalMessageIdentification", inputRequest.CstmrPmtRvsl?.OrgnlGrpInf?.OrgnlMsgId },
                { "originalMessageName",  inputRequest.CstmrPmtRvsl?.OrgnlGrpInf?.OrgnlMsgNmId },
                { "originalCreationDateTime",  inputRequest.CstmrPmtRvsl?.OrgnlGrpInf?.OrgnlCreDtTm },

                { "originalPaymentId",  inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.RvslPmtInfId },
                { "originalTransactionNumber",  inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.OrgnlPmtInfId },
                { "numberOfOriginalTransaction", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.OrgnlNbOfTxs },
                { "totalAmountOfOriginalTransaction", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.OrgnlCtrlSum },
                { "batchBook", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.BtchBookg },
                { "originalPaymentInformationReversal", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.PmtInfRvsl },

                { "rejectionType", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.RvslRsnInf?.AddtlInf },

                { "originalEndToEndIdentification", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.TxInf?.OrgnlEndToEndId },
                { "originalAmount", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.TxInf?.OrgnlInstdAmt?.Text },
                { "returnAmount", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.TxInf?.RvsdInstdAmt?.Text },
                { "debtorSchemaName", inputRequest.CstmrPmtRvsl?.GrpHdr?.DbtrAgt?.FinInstnId?.Othr?.SchmeNm?.Prtry },
                { "creditorSchemaName", inputRequest.CstmrPmtRvsl?.GrpHdr?.CdtrAgt?.FinInstnId?.Othr?.SchmeNm?.Prtry},
                { "purposeCode", inputRequest.CstmrPmtRvsl?.OrgnlPmtInfAndRvsl?.TxInf?.OrgnlTxRef?.Purp?.Cd},
                { "settlementType", inputRequest.CstmrPmtRvsl?.SplmtryData?.Envlp?.Any?.SettlementType},
            };

            return requestDictionary;
        }
    }
}
