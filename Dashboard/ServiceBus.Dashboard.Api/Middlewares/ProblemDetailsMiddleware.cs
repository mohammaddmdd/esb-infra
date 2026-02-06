using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ServiceBus.Dashboard.Api.Problems;
using ServiceBus.Dashboard.Api.Resources;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using ServiceBus.Exceptions;
using Microsoft.Extensions.Logging;
using ServiceBus.Dashboard.Api.Exceptions;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace ServiceBus.Dashboard.Api.Middlewares
{
    public class ProblemDetailsMiddleware
    {
        private readonly IHostingEnvironment env;
        private readonly IStringLocalizer stringLocalizer;
        private readonly JsonSerializerSettings jsonSerializerSettings;
        private readonly ILogger<ProblemDetailsMiddleware> _logger;


        public ProblemDetailsMiddleware(RequestDelegate next, IHostingEnvironment env, IStringLocalizer<SharedResource> stringLocalizer, ILogger<ProblemDetailsMiddleware> logger)
        {
            _logger = logger;
            this.env = env;
            this.stringLocalizer = stringLocalizer;
            jsonSerializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
        }

        public async Task Invoke(HttpContext context)
        {
            Exception exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            if (exception == null)
            {
                return;
            }
            _logger.LogError(exception.Message + Environment.NewLine + exception.InnerException?.Message);
            ProblemDetails problemDetails = null;

            try
            {
                ExceptionDispatchInfo.Capture(exception).Throw();
            }
            //catch (ExceptionHandler ex)
            //{
            //    var ss = ex._httpStatusCode;
            //    problemDetails
            //}
            catch (EntityNotFoundException ex)
            {
                problemDetails = new EntityNotFoundProblemDetails(stringLocalizer, ex);
            }
            catch (InvalidDeleteEntityException ex)
            {
                problemDetails = new InvalidDeleteProblemDetails(stringLocalizer, ex);
            }
            catch (EntityException ex)
            {
                problemDetails = new EntityProblemDetails(ex);
            }
            catch (InvalidModelStateException ex)
            {
                problemDetails = new ModelValidationProblemDetails(stringLocalizer, ex.Key, ex.UserMessage);
            }
            catch (UnAuthorizedException ex)
            {
                problemDetails = new UnAuthorizedExceptionProblemDetails(ex);
            }
            catch (ServerException ex)
            {
                problemDetails = new ServerExceptionProblemDetails(ex);
            }
            catch (Exception ex) when (env.IsDevelopment())
            {
                problemDetails = new DevelopmentUnhandledExceptionProblemDetails(stringLocalizer, ex);
            }
            catch (Exception)
            {
                problemDetails = new UnhandledExceptionProblemDetails(stringLocalizer);
            }
            

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

            var json = JsonConvert.SerializeObject(problemDetails, jsonSerializerSettings);
            await context.Response.WriteAsync(json);
        }
    }
}