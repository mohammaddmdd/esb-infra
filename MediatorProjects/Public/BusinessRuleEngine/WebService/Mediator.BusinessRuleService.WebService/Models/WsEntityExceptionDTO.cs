namespace Mediator.BusinessRule.WebService
{
    public class WsEntityExceptionDTO
    {
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string EntityType { get; set; }
        public string UserMessage { get; set; }
    }
}