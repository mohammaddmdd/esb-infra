using System;

namespace ServiceBus.Exceptions
{
    //
    public class EntityException : Exception
    {
        public EntityException(string message, string userMessage, Type entitytype)
               : this(message, userMessage, entitytype, string.Empty)
        {

        }

        public EntityException(string message, string userMessage, Type entitytype, string entityId,string innerExeption = "")
            : base($"{message}, EntityType = {entitytype.Name}, EntityId = {entityId}")
        {
            InnerExeption = innerExeption;
            Entitytype = entitytype;
            EntityName = entitytype.Name;
            UserMessage = userMessage;
            EntityId = entityId;
        }

        public string InnerExeption { get; }
        public string EntityName { get; }
        public string EntityId { get; }
        public Type Entitytype { get; }
        public string UserMessage { get; }
    }
}