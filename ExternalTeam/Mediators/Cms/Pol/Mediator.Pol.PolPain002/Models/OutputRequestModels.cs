namespace Mediator.Pol.PolPain002.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest,string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var requestDictionary = new Dictionary<string, string>()
            {
                { "serviceName", "pain002" },
                { "userName", username },
                { "password", password },
                { "messageIdentification", inputRequest.CstmrPmtStsRpt?.GrpHdr?.MsgId },
                { "creationDateTime", inputRequest.CstmrPmtStsRpt?.GrpHdr?.CreDtTm },
                { "debtorBankName", inputRequest.CstmrPmtStsRpt?.GrpHdr?.DbtrAgt?.FinInstnId?.BICFI },

                { "originalMessageIdentification", inputRequest.CstmrPmtStsRpt?.OrgnlGrpInfAndSts?.OrgnlMsgId },
                { "originalFileStandard", inputRequest.CstmrPmtStsRpt?.OrgnlGrpInfAndSts?.OrgnlMsgNmId },
                { "originalCreationDateTime", inputRequest.CstmrPmtStsRpt?.OrgnlGrpInfAndSts?.OrgnlCreDtTm },                
                { "registrationState", inputRequest.CstmrPmtStsRpt?.OrgnlGrpInfAndSts?.GrpSts },
                { "rejectionCodeDescription", inputRequest.CstmrPmtStsRpt?.OrgnlGrpInfAndSts?.StsRsnInf?.Rsn?.Cd },
                { "rejectionDescription", inputRequest.CstmrPmtStsRpt?.OrgnlGrpInfAndSts?.StsRsnInf?.AddtlInf },


                { "originalPmtIdentification", inputRequest.CstmrPmtStsRpt?.OrgnlPmtInfAndSts?.OrgnlPmtInfId },
                { "originalSumAmount", inputRequest.CstmrPmtStsRpt?.OrgnlPmtInfAndSts?.OrgnlCtrlSum },
                { "messageNameIdentification", inputRequest.CstmrPmtStsRpt?.OrgnlPmtInfAndSts?.StsRsnInf?.Orgtr?.Nm },
                { "accTrxCreationDateTime", inputRequest.CstmrPmtStsRpt?.OrgnlPmtInfAndSts?.TxInfAndSts?.AccptncDtTm }                
            };

            return requestDictionary;
        }
    }
}
