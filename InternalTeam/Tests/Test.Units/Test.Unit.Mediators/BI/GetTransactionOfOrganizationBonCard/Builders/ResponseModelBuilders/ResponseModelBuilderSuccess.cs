using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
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
            return $@"{{ 
  ""Report"": [
    {{
      ""RDT"": ""{RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss")}"",
      ""C_SGRQHDR_EMVRQDATA_APPPAN"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_IFX_TYPE"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_RQHDR_EMVRQDATA_AUTH_AMT"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_DR_NETWORK_TRN_INFO_BANKID"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_ETWORKTRNINFO_TERMINALID"": ""{RandomGenerator.StringMaker.GetNumeric(4)}"",
      ""C_WORKTRNINFO_NETWORKREFID"": ""{RandomGenerator.StringMaker.GetNumeric(5)}"",
      ""C_HDR_EMVRQDATA_TRNSEQCNTR"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_RSCODE"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_WORKTRNINFO_NETWORKREFID"": ""{RandomGenerator.StringMaker.Get()}"",
      ""C_MVRQDATA_SECONDARYAPPPAN"": """",
      ""C_CARDACCOUNTINFOSTR"": ""{RandomGenerator.StringMaker.Get()}""
    }}]}}";
        }
        #endregion
    }
}
