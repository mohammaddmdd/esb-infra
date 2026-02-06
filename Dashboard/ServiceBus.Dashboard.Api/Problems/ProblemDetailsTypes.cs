using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Problems
{
    public static class ProblemDetailsTypes
    {
        public const string BASE = "";


        public const string MODEL_VALIDATION = BASE + "ModelValidation";
        public const string INVALID_DELETE = BASE + "InvalidDelete";
        public const string ENTITY_NOT_FOUND = BASE + "EntityNotFound";
        public const string ENTITY_EXCEPTION = BASE + "EntityException";
        public const string UNAUTHORIZED_EXCEPTION = BASE + "UnAuthorizedException";
        public const string SERVER_EXCEPTION = BASE + "ServerException";

        public const string UNHANDLED_EXCEPTION = BASE + "UnhandledException";
        public const string DEVELOPMENT_UNHANDLED_EXCEPTION = BASE + "DevelopmentUnhandledException";
    }
}