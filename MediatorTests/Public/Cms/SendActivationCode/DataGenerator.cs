using Xunit;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Models;


namespace MediatorTests.Public.Cms.SendActivationCode
{
    public class DataGenerator
    {
        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {
                    new InputRequest{ },
                    new InputRequest
                    {
                        CorrelationId="ab12df4545thg8758547ab12df4545thg8750000000000000000",
                        DataValidUntilTimestamp="asdf12rt56ef5678jh09",
                        EncActivationCode="ab12df4545thg8758547ab12df4545th",
                        EncActivationMethod=new EncActivationMethod
                        {
                            Type="TEXT_TO",
                            Value="09196887782"
                        },
                        EncDeviceInfo=new EncDeviceInfo
                        {
                            DeviceName="DESKTOP123",
                            FormFactor="PHONE00",
                            OsName="ANDROID00",
                            OsVersion="7.0.0.0",
                            SerialNumber="1238547aw744"
                        },
                        TokenRequestorId=748558961400,
                        TokenUniqueReference="df74855896rgv140054ldfo",
                        Trace=125478456


                    },
                };
                return data;
            }
        }

        public static TheoryData<InputRequest> ValidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {
                    new InputRequest{}
                };
                return data;
            }
        }
        public static TheoryData<InputRequest> InvalidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {
                    new InputRequest
                    {

                    }
                };
                return data;
            }
        }
    }
}
