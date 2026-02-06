namespace Mediator.UnblockDepositAmount
{
    enum CauseEnum
    {
        OBSTRUCTION_ACCORDING_TO_ARTICLE_21_OF_CHEQUE_LAW,
        electronicChequeIssueRequest,
        otherBlockCause,
        payBouncedChequeAmount,
        withOutLegalNationalCode,
        withOutSpecificCodeForForeignPeople,
        blackListConstraint,
        TARHIN_E_VASIGHE,
        RAFE_TARHINE_VASIGHE,
        OBSTRUCTION_ACCORDING_TO_ARTICLE_14_OF_CHEQUE_LAW,
        lostCause,
        branchAdminOrder,
        judicialOrder,
        courtOrderCause,
        keepOrderCause,
        budgetOrganizationOrderCause,
        illegalCustomerCause,
        barratry,
        defraud,
        stolenCause,
        fake
    }
}
