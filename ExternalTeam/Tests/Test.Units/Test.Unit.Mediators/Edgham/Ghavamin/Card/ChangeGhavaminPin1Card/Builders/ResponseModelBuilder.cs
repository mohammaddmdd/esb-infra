using Mediator.Edgham.ChangeGhavaminPin1Card.Models;

namespace Test.Unit.Mediators.Edgham.Ghavamin.Card.ChangeGhavaminPin1Card.Builders
{
    public class ResponseModelBuilder
    {
        #region PrivateFields

        private readonly string _successResponseCode = "0";
        private readonly string _successResponseDesc = "ProcessSuccess";

        private readonly string _pinMatchFailedResponseCode = "211";
        private readonly string _pinMatchFailedResponseDesc = "PINMatchFailure";

        private readonly string _invalidCardFailedResponseCode = "54";
        private readonly string _invalidCardFailedResponseDesc = "InvalidCard";

        #endregion

        public Response BuildGhavaminSuccessResponse()
        {
            return new Response()
            {
                ResponseCode = _successResponseCode,
                ResponseDesc = _successResponseDesc
            };
        }

        public Response BuildPinMatchFailedResponse()
        {
            return new Response()
            {
                ResponseCode = _pinMatchFailedResponseCode,
                ResponseDesc = _pinMatchFailedResponseDesc
            };
        }

        public Response BuildInvalidCardFailedResponse()
        {
            return new Response()
            {
                ResponseCode = _invalidCardFailedResponseCode,
                ResponseDesc = _invalidCardFailedResponseDesc
            };
        }
    }
}
