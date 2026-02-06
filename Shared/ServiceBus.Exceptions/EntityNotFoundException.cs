using System;

namespace ServiceBus.Exceptions
{

    public class EntityNotFoundException : EntityException
    {
        public EntityNotFoundException(Type type, string entityId)
             : this("", type, entityId)
        {

        }

        public EntityNotFoundException(string userMessage, Type type, string entityId)
            : base("Entity not found", userMessage, type, entityId)
        {
        }
    }
}