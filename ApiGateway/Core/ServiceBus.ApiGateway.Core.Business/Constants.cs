namespace ServiceBus.ApiGateway.Core.Business
{
    public class Constants
    {

        public const string RequestMessageId = "RequestMessageId";
        public const string ClientId = "ClientId";
        public const string RequestId = "ReqId";
        public const string CallType = "CallType";
        public const string AcceptVersion = "Accept-Version";
        public const string DLQ = "ActiveMQ.DLQ";
        public const string DLQ_QueueName = "EsbInternal-DlqName";
        public const string DLQ_QueueId = "EsbInternal-DlqId";
        public const string SuperAdminKey = "DashboardAdminToken";
        public const string SuperAdminKeyAccess = "DashboardAdminToken_Access";
        public const string SuperAdminDashboardV2 = "SuperAdminDashboardV2";
        public const string ErrorInSuperAdminRecord = "Error in some system setting.";
        public const string CertificateKey = "Certificate";

        public const string ESB = "ESB";
        public const string ProxyApi = "PROXY";
        public const string BTM = "BTM";
        public const string BTS = "BTS";
        public const string DashboardApi = "DASHBOARDAPI";
        public const string DashboardUi = "DASHBOARDUI";

        public const string IsEncrypted = "#/mxcjCjcTEm0aQZHLdjGcA==#";

        public class Authentication
        {
            public const string DigitalSignature = "DigitalSignature";
            public const string JwtToken = "JwtToken";
            public const string NoAuth = "NoAuth";
            public const string CIFAuth = "CIFAuth";
            public const string BasicAuth = "BaicAuth";
            public const string HttpBasicAuthenticationVer01 = "HttpBasicAuthenticationVer01";
            public const string HttpBasicAuthenticationVer02 = "HttpBasicAuthenticationVer02";
            public const string OAuth2 = "OAuth2";
            public const string ClientIp = "ClientIp";
        }

        public class Header
        {
            public const string ApiKey = "ApiKey";
            public const string ClientIP = "ClientIP";
            public const string Authorization = "Authorization";
            public const string Signature = "Signature";
            public const string EncryptedAesKey = "Encrypted-Aes-Key";
            public const string AesIv = "Aes-Iv";
            public const string AcceptEncoding = "Accept-Encoding";
            public const string ContentEncoding = "Content-Encoding";
            public const string ContentType = "Content-Type";
            public const string ResponseSchema = "Response-Schema";
            public const string SoapAction = "SOAPAction";
        }

        public class ResponseSchema
        {
            public const string ESB = "esb";
            public const string Endpoint = "endpoint";
        }

        public static class Claims
        {
            public const string ApiKey = "ApiKey";
            public const string CustomerId = "CustomerId";
            public const string ClientId = "ClientId";
        }

    }
}