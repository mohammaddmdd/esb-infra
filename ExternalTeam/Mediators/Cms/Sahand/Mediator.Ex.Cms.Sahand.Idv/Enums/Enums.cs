using System;

namespace Mediator.Ex.Cms.Sahand.Idv.Enums
{
    public enum Status
    {
        Success = 0, BusinessFailed = 400, Authentication = 401, Authorization = 403, Timeout = 408, InternalServerError = 500
    }

    public enum ErrorCode
    {
        CARD_NOT_FOUND, CRYPTOGRAPHY_ERROR, DUPLICATE, INVALID_FORMAT, INVALID_JSON, INVALID_LENGTH, INVALID_TOKEN_REQUESTOR,
        INVALID_VALUE, ISSUER_NOT_FOUND, MANA_NOT_FOUND, MISMATCH_DATA, REQUEST_EXPIRED, REQUIRED_FIELD, INVALID_CARD_HOLDER
    }
}
