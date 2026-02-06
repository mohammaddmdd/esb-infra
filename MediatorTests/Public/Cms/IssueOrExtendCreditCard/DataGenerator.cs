using Mediator.In.Cms.IssueOrExtendCreditCard.Models;
using Xunit;

namespace MediatorTests.Public.Cms.IssueOrExtendCreditCard
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyCardPAN(),
                   AddEmptyNationalId(),
                   AddEmptyFileNumber(),
                   AddNonNumericFileNumber(),
                   AddEmptyBranchCode(),
                   AddEmptyRequestType(),
                   AddNonNumericRequestType(),
                   AddEmptyIssueDate(),
                   AddWrongIssueDateFormat(),
                   AddEmptyIssueTime(),
                   AddWrongIssueTimeFormat(),
                   AddEmptyExpireDate(),
                   AddWrongExpireDateFormat(),
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyCardPAN()
        {
            return new RequestModel
            {
                CardPAN = "",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyNationalId()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyFileNumber()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddNonNumericFileNumber()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "a",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyBranchCode()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyRequestType()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddNonNumericRequestType()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "a",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyIssueDate()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddWrongIssueDateFormat()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/50/40",
                IssueTime = "08:00:15",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyIssueTime()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "",
                IssueTime = "",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddWrongIssueTimeFormat()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "0800",
                ExpireDate = "1402/03/27",
                RequestCause = "3"
            };
        }

        private static RequestModel AddEmptyExpireDate()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/07/04",
                IssueTime = "08:00:15",
                ExpireDate = "",
                RequestCause = "3"
            };
        }

        private static RequestModel AddWrongExpireDateFormat()
        {
            return new RequestModel
            {
                CardPAN = "5022296200009930",
                NationalId = "1020304050",
                FileNumber = "1331562",
                BranchCode = "1",
                OldCard = "5022296200002530",
                RequestType = "2",
                IssueDate = "1400/50/40",
                IssueTime = "08:00:15",
                ExpireDate = "1402/50/37",
                RequestCause = "3"
            };
        }

    }
}
