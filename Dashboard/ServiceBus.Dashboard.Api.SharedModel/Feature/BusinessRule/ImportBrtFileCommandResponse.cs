namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule
{
    public record ImportBrtFileCommandResponse(
        bool Result , 
        bool DuplicatedRecordFound);
}
