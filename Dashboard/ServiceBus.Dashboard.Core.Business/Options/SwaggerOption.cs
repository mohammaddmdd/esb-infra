using ServiceBus.Dashboard.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ServiceBus.Dashboard.Core.Business.Options
{
    public class SwaggerOption
    {
        public string Openapi { get; set; }
        public string InfoTitle { get; set; }
        public string InfoVersion { get; set; }
        public string InfoDescription { get; set; }
        public string ExternalDocsUrl { get; set; }
        public string ExternalDocsDescription { get; set; }
        public string ExcelPath { get; set; }
        public string SwaggerJsonPath { get; set; }
        public List<string> GeneralHeaders { get; set; }
        public Dictionary<string, ApiHeadersOption> ApiHeaders { get; set; }

        public void Set(SwaggerOption swaggerOption)
        {
            Openapi = swaggerOption.Openapi;
            InfoTitle = swaggerOption.InfoTitle;
            InfoVersion = swaggerOption.InfoVersion;
            InfoDescription = swaggerOption.InfoDescription;
            ExternalDocsUrl = swaggerOption.ExternalDocsUrl;
            ExternalDocsDescription = swaggerOption.ExternalDocsDescription;
            ExcelPath = swaggerOption.ExcelPath;
            SwaggerJsonPath = swaggerOption.SwaggerJsonPath;
            GeneralHeaders = swaggerOption.GeneralHeaders;
            ApiHeaders = swaggerOption.ApiHeaders;
        }
    }

    public class ApiHeadersOption
    {
        public string ApiName { get; set; }
        public List<string> Headers { get; set; }
    }
}