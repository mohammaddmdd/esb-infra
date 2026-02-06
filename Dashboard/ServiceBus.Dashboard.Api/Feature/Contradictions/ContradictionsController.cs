using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Core.Business.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.Contradictions
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ContradictionsController : DashboardApiController
    {
        private readonly PayaContradictionService payaContradictionService;
        private readonly SatnaContradictionService satnaContradictionService;
        private readonly IssueDocumentContradictionService issueDocumentContradictionService;
        private readonly SiaghContradictionService siaghContradictionService;
        private readonly CardTransferContradictionService cardTransferContradictionService;

        public ContradictionsController(
            ILogger<ContradictionsController> logger,
            PayaContradictionService payaContradictionService,
            SatnaContradictionService satnaContradictionService,
            IssueDocumentContradictionService issueDocumentContradictionService,
            SiaghContradictionService siaghContradictionService,
            CardTransferContradictionService cardTransferContradictionService,
            IHttpContextAccessor httpContextAccessor,
            IRoleService roleService,
            ICurrentUser currentUser,
            DeploymentOption deploymentOption) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
        {
            this.payaContradictionService = payaContradictionService;
            this.satnaContradictionService = satnaContradictionService;
            this.issueDocumentContradictionService = issueDocumentContradictionService;
            this.siaghContradictionService = siaghContradictionService;
            this.cardTransferContradictionService = cardTransferContradictionService;
        }

        [HttpPost, Route("GetPayaContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetPayaContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await payaContradictionService.GetTransactionsAsync(input, ContradictionType.UnKownState);
        }

        [HttpPost, Route("GetSatnaContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetSatnaContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await satnaContradictionService.GetTransactionsAsync(input, ContradictionType.UnKownState);
        }

        [HttpPost, Route("GetIssueDocumentContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetIssueDocumentContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await issueDocumentContradictionService.GetTransactionsAsync(input, ContradictionType.UnKownState);
        }

        [HttpPost, Route("GetSiaghContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetSiaghContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await siaghContradictionService.GetTransactionsAsync(input, ContradictionType.UnKownState);
        }

        [HttpPost, Route("GetPayaSuccessContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetPayaSuccessContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await payaContradictionService.GetTransactionsAsync(input, ContradictionType.Success);
        }

        [HttpPost, Route("GetCardTransferSuccessContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetCardTransferSuccessContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await cardTransferContradictionService.GetTransactionsAsync(input, ContradictionType.Success);
        }

        [HttpPost, Route("GetSatnaSuccessContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetSatnaSuccessContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await satnaContradictionService.GetTransactionsAsync(input, ContradictionType.Success);
        }

        [HttpPost, Route("GetCardTransferContradictions")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<TransactionDto>> GetCardTransferContradictions([FromBody] InputFilterDto input, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            return await cardTransferContradictionService.GetTransactionsAsync(input, ContradictionType.UnKownState);
        }

        [HttpPost, Route("InquiryPaya")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquiryPaya([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await payaContradictionService.InquiryUnKownStateTransactionAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquirySatna")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquirySatna([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await satnaContradictionService.InquiryUnKownStateTransactionAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquiryIssueDocument")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquiryIssueDocument([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await issueDocumentContradictionService.InquiryUnKownStateTransactionAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquirySiagh")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquirySiagh([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await siaghContradictionService.InquiryUnKownStateTransactionAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquirySuccessPaya")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquirySuccessPaya([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await payaContradictionService.InquirySuccessTransactionsAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquirySuccessCardTransfer")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquirySuccessCardTransfer([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await cardTransferContradictionService.InquirySuccessTransactionsAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquirySuccessSatna")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquirySuccessSatna([FromBody] IEnumerable<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await satnaContradictionService.InquirySuccessTransactionsAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

        [HttpPost, Route("InquiryCardTransfer")]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> InquiryCardTransfer([FromBody] List<string> transactionIds, [FromHeader] string dashboardVersion)
        {
            CheckDeploymentAccess(dashboardVersion);
            var transactionsResult = await cardTransferContradictionService.InquiryUnKownStateTransferCardToCardTransactionAsync(transactionIds);
            if (transactionsResult.Count == 0)
                return Ok();

            using (var excel = new ExcelPackage())
            {
                ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("report");
                worksheet.Cells["A1"].LoadFromCollection(transactionsResult, true, OfficeOpenXml.Table.TableStyles.Light1);

                return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Transactions.xlsx");
            }
        }

    }
}