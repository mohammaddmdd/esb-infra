using ServiceBus.ApiGateway.BTM.Ard.Jobs;
using ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocForPasargadToPod;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocument;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.LoanSettlement;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Paya;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.PodPayaTransfer;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.ReceiveInstallmentPod;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna;
using ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment
{
    public class JobEnroller
    {
        #region properties & constructors
        private readonly Options _options;
        private readonly ReverseJobInfoJob _reverseJobInfo;
        private readonly ArdManagerJob _ardManagerService;
        private readonly NotificationJob _notificationService;
        private readonly AsyncReqJob _asyncService;
        private readonly GroupPaymentManagerJob _groupPaymentService;
        private readonly AsyncInquiryJob asyncInquiryJob;
        private readonly AsyncInquiryRegisterFileJob asyncInquiryRegisterFileJob;
        private readonly PayaContradictionManagerJob _payaContradictionService;
        private readonly SatnaContradictionManagerJob _satnaContradictionService;
        private readonly IssueDocumentContradictionManagerJob _IssueDocContradictionService;
        private readonly PodPayaTransferContradictionManagerJob _podPayaTransferContradictionService;
        private readonly ReceiveInstallmentPodContradictionManagerJob _receiveInstallmentPodContradictionService;
        private readonly LoanSettlementContradictionManagerJob _loanSettlementContradictionSerivce;
        private readonly IssueDocForPasargadToPodContradictionManagerJob _issueDocForPasargadToPodContradictionService;
        private readonly ICurrentNodeStateHolder _currentNodeStateHolder;
        protected readonly ILogger<JobEnroller> _logger;
        public JobEnroller(Options options,
            ReverseJobInfoJob reverseJobInfoJob,
            ArdManagerJob ardManager,
            NotificationJob notificationService,
            AsyncReqJob asyncService,
            ICurrentNodeStateHolder currentNodeStateHolder,
            PayaContradictionManagerJob payaContradictionService,
            SatnaContradictionManagerJob satnaContradictionService,
            GroupPaymentManagerJob groupPaymentService,
            IssueDocumentContradictionManagerJob issueDocumentContradictionManagerJob,
            PodPayaTransferContradictionManagerJob podPayaTransferContradictionManagerJob,
            AsyncInquiryJob asyncInquiryJob,
            AsyncInquiryRegisterFileJob asyncInquiryRegisterFileJob,
            ReceiveInstallmentPodContradictionManagerJob receiveInstallmentPodContradictionManagerJob,
            LoanSettlementContradictionManagerJob loanSettlementContradictionManagerjob,
            IssueDocForPasargadToPodContradictionManagerJob issueDocForPasargadToPodContradictionService,
            ILogger<JobEnroller> logger
            )
        {
            _options = options;
            _reverseJobInfo = reverseJobInfoJob;
            _notificationService = notificationService;
            _ardManagerService = ardManager;
            _currentNodeStateHolder = currentNodeStateHolder;
            _asyncService = asyncService;
            _groupPaymentService = groupPaymentService;
            this.asyncInquiryJob = asyncInquiryJob;
            this.asyncInquiryRegisterFileJob = asyncInquiryRegisterFileJob;
            _payaContradictionService = payaContradictionService;
            _satnaContradictionService = satnaContradictionService;
            _IssueDocContradictionService = issueDocumentContradictionManagerJob;
            _podPayaTransferContradictionService = podPayaTransferContradictionManagerJob;
            _receiveInstallmentPodContradictionService = receiveInstallmentPodContradictionManagerJob;
            _loanSettlementContradictionSerivce = loanSettlementContradictionManagerjob;
            _issueDocForPasargadToPodContradictionService = issueDocForPasargadToPodContradictionService;
            _logger = logger;
        }
        #endregion

        public void Enroll()
        {

            _logger.LogDebug("Try to Enroll Jobs");

            _logger.LogDebug($"ReverseJobInfo is: {_options.Job.ReverseJobInfo.Enabled}");
            if (_options.Job.ReverseJobInfo.Enabled)
                _currentNodeStateHolder.Register(_reverseJobInfo);

            _logger.LogDebug($"Ard is: {_options.Job.Ard.Enabled}");
            if (_options.Job.Ard.Enabled)
                _currentNodeStateHolder.Register(_ardManagerService);

            _logger.LogDebug($"Notification is: {_options.Job.Notification.Enabled}");
            if (_options.Job.Notification.Enabled)
                _currentNodeStateHolder.Register(_notificationService);

            _logger.LogDebug($"AsyncReq is: {_options.Job.AsyncReq.Enabled}");
            if (_options.Job.AsyncReq.Enabled)
                _currentNodeStateHolder.Register(_asyncService);

            _logger.LogDebug($"GroupPayment is: {_options.Job.GroupPayment.Enabled}");
            if (_options.Job.GroupPayment.Enabled)
                _currentNodeStateHolder.Register(_groupPaymentService);

            _logger.LogDebug($"PayaContradiction is: {_options.Job.PayaContradiction.Enabled}");
            if (_options.Job.PayaContradiction.Enabled)
                _currentNodeStateHolder.Register(_payaContradictionService);

            _logger.LogDebug($"SatnaContradiction is: {_options.Job.SatnaContradiction.Enabled}");
            if (_options.Job.SatnaContradiction.Enabled)
                _currentNodeStateHolder.Register(_satnaContradictionService);

            _logger.LogDebug($"IssueDocumentContradiction is: {_options.Job.IssueDocumentContradiction.Enabled}");
            if (_options.Job.IssueDocumentContradiction.Enabled)
                _currentNodeStateHolder.Register(_IssueDocContradictionService);

            _logger.LogDebug($"PodPayaTransferContradiction is: {_options.Job.PodPayaTransferContradiction.Enabled}");
            if (_options.Job.PodPayaTransferContradiction.Enabled)
                _currentNodeStateHolder.Register(_podPayaTransferContradictionService);

            _logger.LogDebug($"AsyncInquiry is: {_options.Job.AsyncInquiry.Enabled}");
            if (_options.Job.AsyncInquiry.Enabled)
            {
                _currentNodeStateHolder.Register(asyncInquiryJob);
                _currentNodeStateHolder.Register(asyncInquiryRegisterFileJob);
            }

            _logger.LogDebug($"ReceiveInstallmentPodContradiction is: {_options.Job.ReceiveInstallmentPodContradiction.Enabled}");
            if (_options.Job.ReceiveInstallmentPodContradiction.Enabled)
                _currentNodeStateHolder.Register(_receiveInstallmentPodContradictionService);

            _logger.LogDebug($"LoanSettlementContradiction is: {_options.Job.LoanSettlementContradiction.Enabled}");
            if (_options.Job.LoanSettlementContradiction.Enabled)
                _currentNodeStateHolder.Register(_loanSettlementContradictionSerivce);

            _logger.LogInformation($"IssueDocForPasargadToPod is: {_options.Job.IssueDocForPasargadToPodContradiction.Enabled}");
            if (_options.Job.IssueDocForPasargadToPodContradiction.Enabled)
                _currentNodeStateHolder.Register(_issueDocForPasargadToPodContradictionService);
        }
    }
}