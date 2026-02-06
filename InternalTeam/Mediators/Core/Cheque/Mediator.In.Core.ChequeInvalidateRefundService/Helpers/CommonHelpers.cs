using Mediator.In.Core.ChequeInvalidateRefundService.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.ChequeInvalidateRefundService.Helpers
{
    public static class CommonHelpers
    {
        public static void ValidateRequest(InputRequestModel requestModel)
        {
            if (requestModel.Holders == null || !requestModel.Holders.Any())
                throw new MediatorException(string.Empty, 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Holders", ParamPath = "Holders" } });

            if (requestModel.Refunders == null || !requestModel.Refunders.Any())
                throw new MediatorException(string.Empty, 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Refunders", ParamPath = "Refunders" } });

        }
        public static void HoldersJoins(List<Holder> holders, out string shahabId, out string idCode, out string identifierTypeCode)
        {

            shahabId = string.Empty;
            idCode = string.Empty;
            identifierTypeCode = string.Empty;

            if (holders != null && holders.Any(x => !string.IsNullOrWhiteSpace(x.ShahabId)))
                shahabId = string.Join("#", holders.Select(x => x.ShahabId));

            if (holders != null && holders.Any(x => !string.IsNullOrWhiteSpace(x.IdCode)))
                idCode = string.Join("#", holders.Select(c => c.IdCode));

            if (holders != null && holders.Any(x => !string.IsNullOrWhiteSpace(x.IdentifierTypeCode)))
                identifierTypeCode = string.Join("#", holders.Select(x => x.IdentifierTypeCode));
        }

        public static void RefundersJoins(List<Refunder> refunders, out string refunderShahabId,
            out string refundetIdCode, out string refunderIdentifierTypeCode)
        {
            refunderShahabId = string.Empty;
            refundetIdCode = string.Empty;
            refunderIdentifierTypeCode = string.Empty;

            if (refunders != null && refunders.Any(x => !string.IsNullOrWhiteSpace(x.RefunderShahabId)))
                refunderShahabId = string.Join("#", refunders.Select(x => x.RefunderShahabId));

            if (refunders != null && refunders.Any(x => !string.IsNullOrWhiteSpace(x.RefundetIdCode)))
                refundetIdCode = string.Join("#", refunders.Select(c => c.RefundetIdCode));

            if (refunders != null && refunders.Any(x => !string.IsNullOrWhiteSpace(x.RefunderIdentifierTypeCode)))
                refunderIdentifierTypeCode = string.Join("#", refunders.Select(x => x.RefunderIdentifierTypeCode));

        }

        public static void RefunderAgentsJoins(List<RefunderAgent> refunderAgents,
             out string agentOrLawyerShahabId, out string agentOrLawyerIdCode, out string agentOrLawyerIdentifierTypeCode)
        {

            agentOrLawyerShahabId = string.Empty;
            agentOrLawyerIdCode = string.Empty;
            agentOrLawyerIdentifierTypeCode = string.Empty;

            if (refunderAgents != null && refunderAgents.Any(x => !string.IsNullOrWhiteSpace(x.AgentOrLawyerShahabId)))
                agentOrLawyerShahabId = string.Join("#", refunderAgents.Select(x => x.AgentOrLawyerShahabId));

            if (refunderAgents != null && refunderAgents.Any(x => !string.IsNullOrWhiteSpace(x.AgentOrLawyerIdCode)))
                agentOrLawyerIdCode = string.Join("#", refunderAgents.Select(x => x.AgentOrLawyerIdCode));

            if (refunderAgents != null && refunderAgents.Any(x => !string.IsNullOrWhiteSpace(x.AgentOrLawyerIdentifierTypeCode)))
                agentOrLawyerIdentifierTypeCode = string.Join("#", refunderAgents.Select(x => x.AgentOrLawyerIdentifierTypeCode));
        }
    }
}
