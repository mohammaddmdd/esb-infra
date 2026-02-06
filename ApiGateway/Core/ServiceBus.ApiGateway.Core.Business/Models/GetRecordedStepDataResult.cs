namespace ServiceBus.ApiGateway.Core.Business.Models;

public record GetRecordedStepDataResult(
    string RequestId,
    string Path,
    string Data,
    string Exception);

public record GetRecordedStepDataDto(string DataBaseName,
    string RequestId,
    string Path);
