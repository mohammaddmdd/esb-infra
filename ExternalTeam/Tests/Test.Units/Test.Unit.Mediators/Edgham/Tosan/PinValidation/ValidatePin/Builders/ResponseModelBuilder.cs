using Mediator.Edgham.ChangeGhavaminPin1Card.Models;

namespace Test.Unit.Mediators.Edgham.Tosan.PinValidation.ValidatePin.Builders
{
    public class ResponseModelBuilder
    {
        #region PrivateFields

        private readonly string _successResponseCode = "APPROVE";

        private readonly string _invalidPinFailedResponseCode = "INVALID_PIN";

        private readonly string _invalidPinBlockFailedResponseCode = "INVALID_PINBLOCK";

        #endregion

        public Response BuildTosanSuccessResponse()
        {
            return new Response()
            {
                ResponseCode = _successResponseCode,
            };
        }

        public Response BuildInvalidPinFailedResponse()
        {
            return new Response()
            {
                ResponseCode = _invalidPinFailedResponseCode,
            };
        }

        public Response BuildInvalidPinBlockFailedResponse()
        {
            return new Response()
            {
                ResponseCode = _invalidPinBlockFailedResponseCode,
            };
        }
    }
}
