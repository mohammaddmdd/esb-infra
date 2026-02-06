using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands;
using ServiceBus.Dashboard.Feature.Customers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;

namespace ServiceBus.ApiGateway.Dashboard.Feature.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService customerService;
        private readonly IMapper mapper;
        private readonly ILogger<CustomersController> logger;

        public CustomersController(IMapper mapper, ICustomerService customerService, ILogger<CustomersController> logger)
        {
            this.customerService = customerService;
            this.mapper = mapper;
            this.logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CustomerDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<CustomerDTO>> GetCustomers()
        {
            var customers = await customerService.GetCustomersAsync();
            return mapper.Map<IEnumerable<CustomerDTO>>(customers);
        }

        [HttpGet("{customerId}")]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status200OK)]

        public async Task<CustomerDTO> GetCustomer([FromRoute] int customerId)
        {
            var customer = await customerService.GetCustomerAsync(customerId);
            return mapper.Map<CustomerDTO>(customer);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{customerId}")]

        public async Task DeleteCustomer([FromRoute] int customerId)
        {
            await customerService.DeleteCustomerAsync(customerId);
            logger.DeleteCustomer(customerId);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status200OK)]

        public async Task<CustomerDTO> CreateCustomer([FromBody] CreateCustomerCommand command)
        {
            Customer customer = mapper.Map<Customer>(command);

            await customerService.AddCustomerAsync(customer);
            logger.AddCustomer(customer.Id);
            logger.AddedCustomerInfo(customer);
            return mapper.Map<CustomerDTO>(customer);
        }

        [HttpPut]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status200OK)]

        public async Task<CustomerDTO> UpdateCustomer([FromBody] UpdateCustomerCommand command)
        {
            Customer customer = await customerService.UpdateCustomer(command.CustomerId, command.Name, command.IsEnabled);
            logger.UpdateCustomer(customer.Id);
            logger.UpdatedCustomerInfo(customer);
            return mapper.Map<CustomerDTO>(customer);
        }

        [HttpPut("BulkUpdateEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateModulesEnabledField([FromBody] BulkUpdateEnabledFieldCommand<int> command, CancellationToken cancellationToken)
        {
            return await customerService.BulkUpdateEnabledFieldAsync(command.Ids, command.Enabled, cancellationToken);
        }

        [HttpPut("{customerId}/{isSendSms}/clients")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateCustomerClients([FromBody] List<UpdateCustomerClientCommand> clients, [FromRoute] int customerId, [FromRoute] bool isSendSms)
        {
            var clientUpdateModels = mapper.Map<List<ClientUpdateModel>>(clients);
            await customerService.UpdateCustomerClients(customerId, isSendSms, clientUpdateModels);
            logger.UpdateCustomerClients(customerId);
            logger.UpdatedCustomerClientsInfo(clientUpdateModels);
        }

        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [HttpPost("SHA1")]

        public async Task<string> SHA1([FromBody] TextCommand command)
        {
            return await customerService.SetSHA1(command.Text);
        }
    }
}