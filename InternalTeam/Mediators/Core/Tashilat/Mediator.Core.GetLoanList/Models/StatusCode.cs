namespace Mediator.Core.GetLoanList.Models
{
    enum StatusCode
    {
        REQUEST_LOAN,
        APPROVE_LOAN,
        ISSUE_CONTRACT,
        RECEIVE_SHARE,
        COMPLETE_LOAN_FILE,
        GIVE_LOAN,
        PAYMENT_IN_ADVANCE_GIVE_LOAN,
        PAYMENT_IN_ADVANCE_SETTLED,
        LOAN_PAY_PREPAYMENT,
        LOAN_RECEIVE_PRERECIEVE,
        LOAN_SETTLED,
        LOAN_SPRINT_SETTLED,
        LOAN_REVOKED
    }
}