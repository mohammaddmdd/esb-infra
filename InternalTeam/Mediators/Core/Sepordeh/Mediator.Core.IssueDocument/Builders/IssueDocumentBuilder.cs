using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Mediator.Core.IssueDocument.Builders
{
    public class IssueDocumentBuilder
    {
        public async Task BuildIssueDocument(IBuilder builder, ILogger logger)
        {
            builder.PrePareInputData();
            builder.ValidateRequest();
            await builder.AddTransaction(logger);
            builder.GenerateCoreRequest();
            string missedExtraInfos = builder.CheckExtraInfoRequired();
            if (!string.IsNullOrEmpty(missedExtraInfos))
            {
                logger.LogWarning($"IssueDocument-MissedExtraInfos: {missedExtraInfos}");
            }
        }
    }
}