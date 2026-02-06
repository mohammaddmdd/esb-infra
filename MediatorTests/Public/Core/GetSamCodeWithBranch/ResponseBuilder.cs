namespace MediatorTests.Public.Core.GetSamCodeWithBranch
{
    internal class ResponseBuilder
    {
        #region private fields
        private readonly string _samCode = Faker.RandomNumber.Next(1000000, 9999999).ToString();
        private readonly string _unsuccessBranchCode = Faker.RandomNumber.Next(0, 99).ToString();
        private readonly string transactionCode = "-1";
        private readonly string _coreSuccessRsCode = "AC_01";
        private readonly string _coreUnSuccessResponse = "AC_106";
        private readonly string _coreUnSuccessErrorMessage = "کد شعبه معتبر نیست";

        #endregion

        public string BuildCoreSuccessResponse(string branchCode)
        {
            return BuildSuccessCoreResponseWith(_coreSuccessRsCode, branchCode);
        }

        public string BuildCoreUnsuccessResponse()
        {
            return BuildUnsuccessCoreResponseWith(_coreUnSuccessResponse, _coreUnSuccessErrorMessage);
        }

        public EsbResultData BuildSuccessExpectedEsbResponse(string branchCode)
        {
            return new EsbResultData
            {
                SamCode = _samCode,
                BranchCode = branchCode
            };
        }


        #region  private methods

        private string BuildSuccessCoreResponseWith(string coreRsCode,string branchCode)
        {
            return $@"
            <com.fanap.business.gl.valueobjects.BranchSamCodeVO>
              <samCode>{_samCode}</samCode>
              <branchCode>{branchCode}</branchCode>
              <rsCode>{coreRsCode}</rsCode>
              <transactionCode>{transactionCode}</transactionCode>
              <otherValues/>
              <errorMessage></errorMessage>
              <responseTimeMillis>2933</responseTimeMillis>
              <requestDateTime>1399/10/02-15:16.42.572</requestDateTime>
              <responseDateTime>13  99/10/02-15:16.45.505</responseDateTime>
            </com.fanap.business.gl.valueobjects.BranchSamCodeVO>";
        }

        private string BuildUnsuccessCoreResponseWith(string coreRsCode, string errorMessage)
        {
            return $@"
            <com.fanap.business.gl.valueobjects.BranchSamCodeVO>
              <branchCode>{_unsuccessBranchCode}</branchCode>
              <rsCode>{coreRsCode}</rsCode>
              <transactionCode>{transactionCode}</transactionCode>
              <otherValues/>
              <errorMessage>{errorMessage}</errorMessage>
              <responseTimeMillis>2933</responseTimeMillis>
              <requestDateTime>1399/10/02-15:16.42.572</requestDateTime>
              <responseDateTime>13  99/10/02-15:16.45.505</responseDateTime>
            </com.fanap.business.gl.valueobjects.BranchSamCodeVO>";
        }


        #endregion

    }

    internal class EsbResultData
    {
        public string SamCode { get; set; }
        public string BranchCode { get; set; }
    }
}
