using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entities=ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.Dashboard.Api.Feature.Invoice
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvoicesController
    {
        private readonly IMapper _mapper;
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<InvoicesController> _logger;
        public InvoicesController(IMapper mapper, ILogger<InvoicesController> logger, IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<InvoiceDTO>), StatusCodes.Status200OK)]
        
        public async Task<IEnumerable<InvoiceDTO>> GetInvoices([FromQuery] int? clientId)
        {
            List<Entities.Invoice> invoices = await _invoiceService.GetInvoicesAsync(clientId);
            return _mapper.Map<IEnumerable<InvoiceDTO>>(invoices);
        }

        [HttpGet("preview/{clientId}/{from}/{to}")]
        [ProducesResponseType(typeof(IEnumerable<InvoiceItemDTO>), StatusCodes.Status200OK)]
        
        public async Task<IEnumerable<InvoiceItemDTO>> ShowPreview(int clientId, DateTime from, DateTime to)
        {
            List<InvoiceItemModel> records = await _invoiceService.GetInvoiceItemsAsync(clientId, from, to);
            return _mapper.Map<IEnumerable<InvoiceItemDTO>>(records);
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        
        public async Task<int> CreateInvoice([FromBody] CreateInvoiceCommand model)
        {
            Entities.Invoice invoice = await _invoiceService.CreateInvoiceAsync(
                model.ClientId, model.FromDate, model.ToDate, model.Discount, model.AgreedCost);
            _logger.AddInvoice(invoice.Id);
            _logger.AddedInvoiceInfo(invoice);
            return invoice.Id;
        }

        [HttpGet("{invoiceId}")]
        [ProducesResponseType(typeof(InvoiceDTO), StatusCodes.Status200OK)]
        
        public async Task<InvoiceDTO> GetInvoice([FromRoute] int invoiceId)
        {
            InvoiceModel invoice = await _invoiceService.GetInvoiceByIdAsync(invoiceId);
            return _mapper.Map<InvoiceDTO>(invoice);
        }

        [HttpPost("{invoiceId}/SetState")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        
        public async Task SetInvoiceState([FromRoute] int invoiceId, [FromBody] SetInvoiceStateCommand command)
        {
            await _invoiceService.SetInvoiceState(invoiceId, command.State);
            _logger.ChangeInvoiceState(invoiceId, command.State);
        }
    }
}