using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Core.Business.Exceptions
{
    public class ServerException : Exception
    {
        private IEnumerable<IdentityError> _identityErrors;
        public ServerException(string message, string userMessage, IEnumerable<IdentityError> identityErrors = null)
          : base(message)
        {
            UserMessage = userMessage;
            this._identityErrors = identityErrors;
        }

        public string UserMessage { get; }
    }
}
