using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.Installment.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
  <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
            basedir=""/resources/service_patterns"">
    <usecase usePattern=""true"" pattern=""installment.txt"" subsystem=""loan"" name=""installment"">
      <request no=""1"">
        <rands value=""""/>
      </request>
      <request no=""2"">
        <parameter key=""branchGroupCode"" value=""select entityId from ConstObjectiveElement where code='ALL_BRANCHES_BRANCH_GROUP'"" type=""query""/>
        <parameter key=""fileNumber"" value=""{inputRequestModel.FNAndRS}"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""3"">
        <parameter key=""id"" value=""select id from LoanFile where fileNumber||'/'||nvl(respiteSerial,'') ='{inputRequestModel.FNAndRS}'"" type=""query""/>
        <rands value=""""/>
      </request>
      <request no=""4"">
        <parameter key=""amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""5"">
        <rands value=""""/>
      </request>
      <request no=""6"">
        <parameter key=""chequeType"" value=""common"" type=""constant""/>
        <parameter key=""updateIndex"" value=""0"" type=""constant""/>
        <parameter key=""theOrg"" value=""on"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""7"">
        <parameter key=""shouldDeleteMainAccount"" value=""false"" type=""constant""/>
        <parameter key=""skipDebtorDepositWithdrawValidation"" value=""false"" type=""constant""/>
        <parameter key=""comment"" value=""دريافت وجه"" type=""constant""/>
        <parameter key=""hasPressedAddAndCommit"" value=""true"" type=""constant""/>
        <parameter key=""chequeType"" value=""common"" type=""constant""/>
        <parameter key=""isDepositDummy"" value=""false"" type=""constant""/>
        <parameter key=""cashChequeAmount"" value=""0"" type=""constant""/>
        <parameter key=""type"" value=""select id from ConstantCategoryElement where code='debtorDepositTransferType'"" type=""query""/>
        <parameter key=""hasDeletedTravelCheque"" value=""false"" type=""constant""/>
        <parameter key=""isDepositHidden"" value=""false"" type=""constant""/>
        <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}"" type=""constant""/>
        <parameter key=""skipDebtorDepositAmountValidation"" value=""false"" type=""constant""/>
        <parameter key=""editableRowIndex"" value=""0"" type=""constant""/>
        <parameter key=""transferAmount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
        <parameter key=""isRowReadOnly"" value=""false"" type=""constant""/>
        <parameter key=""transferMoneyBillNumber"" value=""{inputRequestModel.BillNumber}"" type=""constant""/>
        <parameter key=""theOrg"" value=""on"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""8"">
        <parameter key=""selectedFormula"" value=""{inputRequestModel.NowDateTime}"" type=""constant""/>
        <parameter key=""cBox0"" value=""on"" type=""constant""/>
        <parameter key=""observedSignatures"" value=""skip"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""9"">
        <parameter key=""shouldDeleteMainAccount"" value=""false"" type=""constant""/>
        <parameter key=""comment"" value=""دريافت وجه"" type=""constant""/>
        <parameter key=""skipDebtorDepositWithdrawValidation"" value=""false"" type=""constant""/>
        <parameter key=""chequeType"" value=""common"" type=""constant""/>
        <parameter key=""isDepositDummy"" value=""false"" type=""constant""/>
        <parameter key=""cashChequeAmount"" value=""0"" type=""constant""/>
        <parameter key=""type"" value=""select id from ConstantCategoryElement where code='debtorDepositTransferType'"" type=""query""/>
        <parameter key=""hasDeletedTravelCheque"" value=""false"" type=""constant""/>
        <parameter key=""isDepositHidden"" value=""false"" type=""constant""/>
        <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}"" type=""constant""/>
        <parameter key=""skipDebtorDepositAmountValidation"" value=""false"" type=""constant""/>
        <parameter key=""transferAmount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
        <parameter key=""editableRowIndex"" value=""0"" type=""constant""/>
        <parameter key=""isRowReadOnly"" value=""false"" type=""constant""/>
        <parameter key=""transferMoneyBillNumber"" value=""{inputRequestModel.BillNumber}"" type=""constant""/>
        <parameter key=""theOrg"" value=""on"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""10"">
        <parameter key=""shouldDeleteMainAccount"" value=""false"" type=""constant""/>
        <parameter key=""skipDebtorDepositWithdrawValidation"" value=""false"" type=""constant""/>
        <parameter key=""comment"" value=""دريافت وجه"" type=""constant""/>
        <parameter key=""chequeType"" value=""common"" type=""constant""/>
        <parameter key=""dispatchArgument"" value=""save-document"" type=""constant""/>
        <parameter key=""isDepositDummy"" value=""false"" type=""constant""/>
        <parameter key=""cashChequeAmount"" value=""0"" type=""constant""/>
        <parameter key=""type"" value=""select id from ConstantCategoryElement where code='debtorDepositTransferType'"" type=""query""/>
        <parameter key=""hasDeletedTravelCheque"" value=""false"" type=""constant""/>
        <parameter key=""isDepositHidden"" value=""false"" type=""constant""/>
        <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}"" type=""constant""/>
        <parameter key=""skipDebtorDepositAmountValidation"" value=""false"" type=""constant""/>
        <parameter key=""editableRowIndex"" value=""0"" type=""constant""/>
        <parameter key=""transferAmount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
        <parameter key=""isRowReadOnly"" value=""false"" type=""constant""/>
        <parameter key=""transferMoneyBillNumber"" value=""{inputRequestModel.BillNumber}"" type=""constant""/>
        <parameter key=""theOrg"" value=""on"" type=""constant""/>
        <rands value=""""/>
      </request>
      <request no=""11"">
        <rands value=""""/>
      </request>
    </usecase>
  </usecases>
</list>";
        }
    }
}
