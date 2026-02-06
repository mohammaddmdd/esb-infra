using Test.Unit.Shared.Models;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.ResponseModel
{
    public class BaseResponseModelBuilderUnsuccess
    {
        private string rsCode;
        private string inputData;
        private int errorCode;

        public BaseResponseModelBuilderUnsuccess(int errorCode,string rsCode, string inputData)
        {
            this.rsCode = rsCode;
            this.inputData = inputData;
            this.errorCode = errorCode;
        }

        public InputTest UnsuccessModel
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { errorCode },
                    RequestBody = BuildInvalidModel(rsCode,inputData)
                };
            }
        }
        private static string BuildInvalidModel(string rscode, string inputData)
        {
            return $@"<com.fanap.cms.service.valueobjects.OTPGenerationResultVO>\n  
                        <rsCode>{rscode}</rsCode>\n
                        <inputData>{inputData}</inputData>\n
                        <message>اطلاعات ورودي صحيح نیست</message>\n
                        <coreRSCode></coreRSCode>\n
                    </com.fanap.cms.service.valueobjects.OTPGenerationResultVO>";
        }
    }

}
