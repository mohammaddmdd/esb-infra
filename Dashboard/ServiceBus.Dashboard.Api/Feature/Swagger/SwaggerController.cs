using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Swagger.Models;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Models;
using ServiceBus.Dashboard.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.Swagger
{
    [Route("api/[controller]")]
    [ApiController]
    public class SwaggerController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ISwaggerService _swaggerService;
        private readonly ILogger<SwaggerController> _logger;
        private readonly SwaggerOption _swaggerOption;

        public SwaggerController(
            ISwaggerService swaggerService,
            IMapper mapper,
            ILogger<SwaggerController> logger,
            SwaggerOption swaggerOption)
        {
            _swaggerService = swaggerService;
            _mapper = mapper;
            _logger = logger;
            _swaggerOption = swaggerOption;
        }

        [HttpGet("downloadSwaggerFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DownloadFile()
        {
            try
            {
                _logger.LogInformation("start download swagger file.");

                var swaggerModels = new SwaggerModels();
                var paths = new Dictionary<string, object>();
                var Schemas = new Dictionary<string, object>();

                // Generate Swagger
                var moduleSwaggerModels = await _swaggerService.ModuleListAsync();

                foreach (var item in moduleSwaggerModels.OrderBy(s => s.Name))
                    GeneratePathsAndSchemas(item, paths, Schemas);

                swaggerModels.Openapi = _swaggerOption.Openapi;
                swaggerModels.Info = Info.Set(_swaggerOption);
                swaggerModels.ExternalDocs = ExternalDocs.Set(_swaggerOption);
                swaggerModels.Paths = paths;
                swaggerModels.Components = new Components { Schemas = Schemas };

                // Create Excel
                var resultMessages = await _swaggerService.ResultMessageListAsync();
                CreateExcel(resultMessages);

                var json = JsonConvert.SerializeObject(swaggerModels);

                if (System.IO.File.Exists(_swaggerOption.SwaggerJsonPath))
                    System.IO.File.Delete(_swaggerOption.SwaggerJsonPath);
                System.IO.File.WriteAllText(_swaggerOption.SwaggerJsonPath,
                                            json.Replace("\"items\":null", string.Empty).Replace("\"nullable\":false,", string.Empty));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #region Swagger
        private void GeneratePathsAndSchemas(ModuleSwaggerModels module, Dictionary<string, object> paths, Dictionary<string, object> Schemas)
        {
            try
            {
                // Set Paths And Schemas
                foreach (var item in module.ModuleApis)
                {
                    // Set Headers
                    var parameters = new List<SwaggerParameter>();
                    SetParameterAuth(parameters, module.AuthenticationSchema);
                    SetParameterHeader(parameters, module, item);
                    // Set Caching Headers
                    if (item.EnableCaching)
                        SetParameterCacheHeader(parameters);

                    if (item.ModuleApiInputOutpuTypes.Where(s => s.IsActive).Count() > 0)
                    {
                        paths.Add($"/{module.ModuleSection}/{item.ApiUrl}".Replace("//", "/"), new Dictionary<string, Paths> { { item.MethodType.ToString().ToLower(), Paths.Set(item, parameters) } });
                        foreach (var InputOutput in item.ModuleApiInputOutpuTypes.Where(s => s.IsActive && s.BankName == "dotin"))
                        {
                            if (InputOutput.IsOutput)
                                Schemas.Add($"{item.ModuleName}-{item.ApiUrl.Replace("/", string.Empty).Replace("//", string.Empty)}-Output", ComponentsSchemas.Set("object", GetModuleApiInputOutputTypes(InputOutput, "IResponseBody"), 0));
                            else
                                Schemas.Add($"{item.ModuleName}-{item.ApiUrl.Replace("/", string.Empty).Replace("//", string.Empty)}-Input", ComponentsSchemas.Set("object", GetModuleApiInputOutputTypes(InputOutput, "IRequestBody"), 0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Module Name:{module.Name} - Error Message:{ex.Message}", ex);
            }
        }

        private void SetParameterCacheHeader(List<SwaggerParameter> parameters)
        {
            parameters.Add(SwaggerParameter.Set("UseCache", "header", "int", "نحوه دریافت پاسخ"));
            parameters.Add(SwaggerParameter.Set("CacheKey", "header", "string", "کلید کش"));
            parameters.Add(SwaggerParameter.Set("ExpireTime", "header", "string", "زمان انقضاء"));
            parameters.Add(SwaggerParameter.Set("AcceptResponse", "header", "string", "اعتبارسنجی پاسخ"));
        }

        private List<SwaggerAssemblyBasicInfoModel> GetModuleApiInputOutputTypes(ModuleApiInputOutpuTypesSwaggerModels apiOutputModels, string types)
        {
            List<SwaggerAssemblyBasicInfoModel> outputs = null;
            if (apiOutputModels != null)
            {

                if (apiOutputModels.Dll != null)
                {
                    try
                    {
                        var dll = Assembly.Load(apiOutputModels.Dll);
                        var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name.Equals(types, StringComparison.OrdinalIgnoreCase)));
                        var counterInput = 1;
                        outputs = AssemblySwaggerHelper.GetAssemblyProperties(type, new List<SwaggerAssemblyBasicInfoModel>(), ref counterInput);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }
            }

            return outputs;
        }

        private void SetParameterAuth(List<SwaggerParameter> parameters, string authenticationSchema)
        {
            switch (authenticationSchema)
            {
                case "Mediator.Authentication.CIFAuth":
                case "Mediator.Authentication.BaicAuth":
                case "Mediator.Authentication.NoAuth":
                    parameters.Add(SwaggerParameter.Set("ApiKey", "header", "string", "کلید Api", true));
                    break;
                case "Mediator.Authentication.DigitalSignature":
                    parameters.Add(SwaggerParameter.Set("ApiKey", "header", "string", "کلید Api", true));
                    parameters.Add(SwaggerParameter.Set("Signature", "header", "string", "امضای دیجیتال", true));
                    break;
                case "Mediator.Authentication.JwtToken":
                case "Mediator.Authentication.HttpBasicAuthenticationVer01":
                case "Mediator.Authentication.HttpBasicAuthenticationVer02":
                    parameters.Add(SwaggerParameter.Set("Authorization", "header", "string", "توکن", true));
                    break;
                case "Mediator.Authentication.ClientIp":
                    break;
            }
        }

        private void SetParameterHeader(List<SwaggerParameter> parameters, ModuleSwaggerModels module, ModuleApiSwaggerModels api)
        {
            // Add General Headers
            _swaggerOption.GeneralHeaders.ForEach(header => parameters.Add(SwaggerParameter.Set(header, "header", "string")));

            // Add Api Headers
            var serviceHeaders = _swaggerOption.ApiHeaders.Values.FirstOrDefault(s => s.ApiName == $"{module.ModuleSection}/{api.ApiUrl}".Replace("//", "/"))?.Headers;
            if (serviceHeaders != null && serviceHeaders.Any())
                serviceHeaders.ForEach(header => parameters.Add(SwaggerParameter.Set(header, "header", "string")));

            var transforms = _mapper.Map<List<TransformHeaderDTO>>(
                         api.Headers.Where(s => s.ModuleApiId != null || s.ModuleApiStepId != null).OfType<TransformHeader>());

            if (transforms.Count > 0)
                transforms.Where(s => s.HeaderType == HeaderType.Input).ToList().ForEach(header => parameters.Add(SwaggerParameter.Set(header.IncomingName, "header", "string")));
            else
            {
                transforms = _mapper.Map<List<TransformHeaderDTO>>(
                         module.Headers.Where(s => s.ModuleId != null).OfType<TransformHeader>());
                transforms.Where(s => s.HeaderType == HeaderType.Input).ToList().ForEach(header => parameters.Add(SwaggerParameter.Set(header.IncomingName, "header", "string")));
            }

            parameters.Distinct();
        }
        #endregion

        #region Excel
        private void CreateExcel(List<ServiceBus.ApiGateway.Core.Business.Entities.ResultMessage> resultMessages)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Creating an instance
            // of ExcelPackage
            using (ExcelPackage excel = new ExcelPackage())
            {
                // name of the sheet
                var workSheet = excel.Workbook.Worksheets.Add("ResultMessage");

                // setting the properties
                // of the work sheet 
                workSheet.TabColor = System.Drawing.Color.Black;
                workSheet.DefaultRowHeight = 12;

                // Setting the properties
                // of the first row
                workSheet.Row(1).Height = 20;
                workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                workSheet.Row(1).Style.Font.Bold = true;

                workSheet.Column(1).Width = 7;
                workSheet.Column(2).Width = 7;
                workSheet.Column(3).Width = 25;
                workSheet.Column(4).Width = 75;
                workSheet.Column(5).Width = 75;
                workSheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                workSheet.Column(2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Header of the Excel sheet
                workSheet.Cells[1, 1].Value = "ردیف";
                workSheet.Cells[1, 2].Value = "کد";
                workSheet.Cells[1, 3].Value = "عنوان";
                workSheet.Cells[1, 4].Value = "پیام فارسی";
                workSheet.Cells[1, 5].Value = "پیام انگلیسی";
                workSheet.Cells[1, 1].Style.Fill.SetBackground(System.Drawing.Color.Silver);
                workSheet.Cells[1, 2].Style.Fill.SetBackground(System.Drawing.Color.Silver);
                workSheet.Cells[1, 3].Style.Fill.SetBackground(System.Drawing.Color.Silver);
                workSheet.Cells[1, 4].Style.Fill.SetBackground(System.Drawing.Color.Silver);
                workSheet.Cells[1, 5].Style.Fill.SetBackground(System.Drawing.Color.Silver);

                // Inserting the article data into excel
                // sheet by using the for each loop
                // As we have values to the first row 
                // we will start with second row
                int recordIndex = 2;

                foreach (var article in resultMessages)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = article.RsCode;
                    workSheet.Cells[recordIndex, 3].Value = article.Title;
                    workSheet.Cells[recordIndex, 4].Value = article.FaMessage;
                    workSheet.Cells[recordIndex, 5].Value = article.EnMessage;

                    recordIndex++;
                }

                // By default, the column width is not 
                // set to auto fit for the content
                // of the range, so we are using
                // AutoFit() method here. 
                //workSheet.Column(1).AutoFit();
                //workSheet.Column(2).AutoFit();

                // file name with .xlsx extension 
                string p_strPath = _swaggerOption.ExcelPath;

                if (System.IO.File.Exists(p_strPath))
                    System.IO.File.Delete(p_strPath);

                // Create excel file on physical disk 
                FileStream objFileStrm = System.IO.File.Create(p_strPath);
                objFileStrm.Close();

                // Write content to excel file 
                System.IO.File.WriteAllBytes(p_strPath, excel.GetAsByteArray());
                //Close Excel package
                excel.Dispose();
            }
        }
        #endregion
    }
}
