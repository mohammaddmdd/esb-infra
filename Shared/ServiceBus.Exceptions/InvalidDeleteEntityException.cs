using System;

namespace ServiceBus.Exceptions
{
    public class InvalidDeleteEntityException : EntityException
    {
        public InvalidDeleteEntityException(Type type, string entityId)
            : this("", type, entityId)
        {
        }

        public InvalidDeleteEntityException(string userMessage, Type type, string entityId)
           : base("Invalid Delete", userMessage, type, entityId)
        {
        }
    }
}