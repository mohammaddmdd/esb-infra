using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared
{
    public static class ValidValues
    {
        public static string JSonContentType = "json";
        public static string EsbSymmetricKey = "3EE67EC3-FF27-4A86-853E-8617B0C9D4D2";

        public static string SuccessResponseBodyWithoutResultData = "{\"rsCode\": 0,\"isSuccess\": true,\"message\": \"عمليات با موفقيت انجام شد\"}";
        public static string SuccessResponseBodyWithResultData = "{\"RsCode\": 0,\"IsSuccess\": true,\"Message\": \"عمليات با موفقيت انجام شد\",\"ResultData\": [{\"rsCode\": 0,\"isSuccess\": true,\"message\": \"عمليات با موفقيت انجام شد\",\"transactionId\": \"C5163-E733bedbe33ea46ff83c0a7f35769bb18-20220219144647340-3554\"}]}";

        public static string RequestBody = "{\"TransactionId\":\"C5222-Eef1729b3c1c94089ad9e74595cb20d4e-2592\",\"RequestId\":\"4ce80bd479ed4b63b73b32d920a07d20\"}";//"{\"rsCode\": 0,\"isSuccess\": true,\"message\": \"عمليات با موفقيت انجام شد\",\"transactionId\": \"C5163-E733bedbe33ea46ff83c0a7f35769bb18-20220219144647340-3554\"}";
        public static string PrivateKey = "<RSAKeyValue><Modulus>qfAq9vTPdu07BdrOyqIzMpZw4atD+Ax485UvXQ/IswGu/VVNSVJWXyDThkQFX+48CFBZBweHgvup21DQOmobts09t2xag8xnkWpCEAOhM61Z/LPjYIL+kxro9tI8U8voqeR5lJ2jqYFIfwh2pMr6Yha98GpQI2x1LRUjQ+fun5c=</Modulus><Exponent>AQAB</Exponent><P>2Md0grSzub3rYPuU3hN/kGi1t1vH1Gql1RTB7Ezgng+blV6pFzEuHfq8YmqSaoOCfS/GQWlANK/eypbaYH0V4Q==</P><Q>yK8uwhfbcvPDaOnQvgIo52kUnVT0qnpgS9WoCNLJ+WT0QBApauQMCR/VX/038N2PxEmXAih3opJmQnrBpM/0dw==</Q><DP>0J5yk+8PH2uUgArdYzLkircaWdEr6FKSMRP+5Ee/yp0+n2sv0y/zL8rDTPs+2N6iz5MQepatwYaXI+Q1WLJIQQ==</DP><DQ>G7i/T8Z15PoxSyPJVwX7WoQUeetLZOVEuhUIgjeD+PRuHQ9eeUqJMxV3pyvWd2pTuryjpIOsiwOIJrTIXRjw3w==</DQ><InverseQ>JI1kniYmYT8arZCcJ97yEiYTg/j5qY7aIsTLpMmgNvoKpdy5CeXRZ0CtHjEbOl6AaJeZ9dXowAc8QPgeYBRk9w==</InverseQ><D>hK/crDScJMy4cCrXmgoplY83lkymZnA+pFpQwAYJ/BMNcgp/rQdYHzC/WC+WTr/yKb+qs71iRph/mJmx7FpbRgtnhsoXofBuEQSLNhZhM5HZxRLltIDq/lNYON6QeWFWYd5q1QK1JSaxg3lXMaE/gMERqR/wQIofVGKwfniLF8E=</D></RSAKeyValue>";

        public static byte[] RequestBodyByte = "{ \"CustomerNumber\":\"10007\" }".ConvertToBytes();

        public static string Signature = "c6OtBwhSgZGjCSv285ZPQRnZ8nY736u+KFnkFxxB71h9cj9wMds77Yhr2vnc0QL6gb4DiCp0vPWGP4mu7SsikFj/fLzH53/jZvHLwUkc37A9BJtQxDUH84fhwc8FPsCHcTXFjQ2CEP3K3QriQzpPOjexOt/OrSbAm20GaikYAFY=";
        public static string OAuth_2 = "eyJraWQiOiJyc2ExIiwiZW5jIjoiQTI1NkNCQy1IUzUxMiIsImFsZyI6IlJTQS1PQUVQLTI1NiJ9.PeYin1c8L9GKa2nHc6z58Eh186Gl9mXqgAgUnTcqfcI7MIoCa-Fca3zqXY2xDLmHUmjL0CM7tgFj5hxTXdqsPsEnDJcV-FPsVpfI4wLA3KUGl8MCndaJTNTcVYdXHiYtuYkgLiGJ5-P-g9SlJbZRsTU8a1Xw6FXcMydXAydKgl4V3tDDo20uwXjOq89I9R0wK6RnEuc6Brl54dJ9uWYF_g_RubO4OdrSX15H-0JAUjgUQ-jCVw_Q4eRkx8xoKDdYQED-tw8sbct8FpUBDeF56oNMFLoj-yTZflHmX6e_6b-13MemrIN-kEQAfLi6nK1QqCbEdeq70ZTBH81bUA_5XQ.d3t-eybRwX7PEgNSJiGMqQ.CZ4qy_dxerFrID_nr6XAA6_IekUxwamB8bZqz0xHZpwHXIlmyDeq0eGZYZahvPPqQVPjBzlpq8N0OwjDsReWTo1LQ8QKcR9KSz6OBJIwYZciMoMSBl7k-RSc0ITnRYZBO2bcaCPJypJ2ecCT-RN5-WJb6O53ZORMXu4XrTAUGlXF0O0Hc8Tdot06So-8LgVrWZj8roxWSej-gXphB6aRnYZj-d3YT5RPBSLs-ueuKmM.OqaydS3V-N9cSI-9poeBgC_uqJy7P1IMV61bPt_7VSU";

        public static string PathMediator_NoAuth = "D:\\Mediators\\Mediator.Authentication.NoAuth.dll";
        public static string PathMediator_OAuth2 = "D:\\Mediators\\Mediator.Authentication.OAuth2.dll";
        
        public static string RequestId = "03c5acad-3afa-4476-a428-a19dfc0435d0";
        public static string EncryptedRequestIdWithEsbSymetricKey = "E32y7e+2pL/o03dZgEq6R6ZyQWKE6WXkWegd2f5+g3YDweZUQB01E6+fvHNa5gGKfgoPgsRMI/QLkEYGZ1rzWM8B84mn10it+jcNk3sxBe4=";

        public static string Ip = "10.100.8.22"; 
        public static string Ip2 = "10.100.8.23"; 
        public static string Ip3 = "10.100.8.24"; 

        public const int InvalidAuthenticationTypeRsCode = 800;
        
        public const int DbId = 1;
        public const string DbIdAsStr = "1";
        
        
        public const string EntityNotFoundMessage = "Entity not found";
        public const string DuplicateIpAddressMessage = "Duplicate IpAddress";
        

        public static string CorrelationID = "SAMADZADEGAN152/NewWebApi:08c5493285ca49e0b192856b1856ee12-IntiateEsb";
        private static Response _successResponse;

        public static string ConnectionString = "Data Source=10.100.8.238;Initial Catalog=EsbEndVersion;Persist Security Info=True;User ID=AppUser;Password=123;MultipleActiveResultSets=True;Max Pool Size=32767;Connection Timeout=500;Command Timeout=500;TrustServerCertificate=True";

        public static Response GetValidSuccessResponse()
        {
            if (_successResponse != null)
                return _successResponse;

            var headerDictionary = new HeaderDictionary();
            headerDictionary.Add("Response-Schema", "endpoint");
            _successResponse = new Response(headerDictionary)
            {
                StatusCode = 200,
                Body = new byte[1],
                ContentLength = 91,
                ContentType = "application/json"
            };
            return _successResponse;
        }


    }
}
