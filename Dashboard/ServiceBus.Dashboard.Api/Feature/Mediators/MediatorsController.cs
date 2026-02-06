using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Models;
using System;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Command;
using System.Text;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;


namespace ServiceBus.Dashboard.Api.Feature.Mediators
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MediatorsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IMediatorService mediatorService;
        private readonly ILogger<MediatorsController> logger;
        private readonly IMediatorExceptionFactory _mediatorExceptionFactory;
        private readonly MediatorsSettingOption _mediatorsSettingOption;

        public MediatorsController(
            IMediatorService mediatorService,
            IMapper mapper,
            ILogger<MediatorsController> logger,
             MediatorsSettingOption mediatorsSettingOption,
        IMediatorExceptionFactory mediatorExceptionFactory)
        {
            this.mediatorService = mediatorService;
            this.mapper = mapper;
            this.logger = logger;
            _mediatorExceptionFactory = mediatorExceptionFactory;
            _mediatorsSettingOption = mediatorsSettingOption;
        }

        [ProducesResponseType(typeof(IEnumerable<MediatorDTO>), StatusCodes.Status200OK)]
        [HttpGet]

        public async Task<IEnumerable<MediatorDTO>> GetMediators()
        {
            List<Mediator> mediators = await mediatorService.GetMediatorListAsync();
            return mapper.Map<IEnumerable<MediatorDTO>>(mediators);
            //var result = mapper.Map<IEnumerable<MediatorDTO>>(mediators);
            ////foreach (var item in result)
            ////    item.MediatorApis = await GetMediatorApis(item);
            //return result;
        }

        //private async Task<string> GetMediatorApis(MediatorDTO mediatorDTO)
        //{
        //    if (string.IsNullOrEmpty(mediatorDTO.NameSpace))
        //        return string.Empty;
        //    List<ModuleApi> moduleApis = await moduleService.GetModuleApiListAsync(mediatorDTO.NameSpace);

        //    if (moduleApis == null || moduleApis?.Count == 0)
        //        return string.Empty;

        //    string result = string.Empty;

        //    for (int i = 0; i < moduleApis.Count; i++)
        //    {
        //        result += moduleApis[i].Module.Name + "-" + moduleApis[i].ApiName;
        //        if (i != moduleApis.Count - 1)
        //            result += ", " + "\n";

        //    }
        //    return result;
        //}

        [ProducesResponseType(typeof(MediatorDTO), StatusCodes.Status200OK)]
        [HttpGet("WithMediatorType/{mediatorType}")]

        public async Task<IEnumerable<MediatorDTO>> GetMediatorWithMediatorType([FromRoute] int mediatorType)
        {
            List<Mediator> mediators = await mediatorService.GetMediatorListWithMediatorTypeAsync(mediatorType);
            return mapper.Map<IEnumerable<MediatorDTO>>(mediators);
        }



        [ProducesResponseType(typeof(MediatorDTO), StatusCodes.Status200OK)]
        [HttpGet("{mediatorId}")]

        public async Task<MediatorDTO> GetMediator([FromRoute] Guid mediatorId)
        {
            Mediator mediator = await mediatorService.GetMediatorWithDetailsAsync(mediatorId);

            return mapper.Map<MediatorDTO>(mediator);
        }

        [ProducesResponseType(typeof(IEnumerable<MediatorRegexDTO>), StatusCodes.Status200OK)]
        [HttpGet("{mediatorId}/regexs")]

        public async Task<IEnumerable<MediatorRegexDTO>> GetMediatorRegexs([FromRoute] Guid mediatorId)
        {
            List<MediatorRegex> mediatorRegexs = await mediatorService.GetMediatorRegexListAsync(mediatorId);

            return mapper.Map<IEnumerable<MediatorRegexDTO>>(mediatorRegexs);
        }

        [HttpPut("{mediatorId}/regexs")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateMediatorRegex([FromBody] UpdateMediatorRegexCommand updateMediatorRegex, [FromRoute] Guid mediatorId)
        {
            var mediatorRegexUpdateModel = mapper.Map<MediatorRegexUpdateModel>(updateMediatorRegex);
            await mediatorService.UpdateMediatorRegexAsync(mediatorId, mediatorRegexUpdateModel);
        }
        
        [HttpPut("{mediatorId}/BulkUpdateRegexEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateRegexEnabledField([FromRoute] Guid mediatorId, [FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
        {
            return await mediatorService.BulkUpdateRegexEnabledFieldAsync(mediatorId, command.Ids, command.Enabled, cancellationToken);
        }

        [HttpPost]
        [ProducesResponseType(typeof(MediatorDTO), StatusCodes.Status200OK)]

        public async Task<MediatorDTO> AddMediator([FromBody] CreateMediatorCommand command)
        {
            MediatorCreateModel mediatorCreateModel = mapper.Map<MediatorCreateModel>(command);
            var mediator = await mediatorService.AddMediatorAsync(mediatorCreateModel);
            return mapper.Map<MediatorDTO>(mediator);
        }

        [HttpPost("{mediatorId}/regexs")]
        [ProducesResponseType(typeof(MediatorRegexDTO), StatusCodes.Status200OK)]

        public async Task<MediatorRegexDTO> AddMediatorRegex([FromBody] CreateMediatorRegexCommand command, [FromRoute] Guid mediatorId)
        {
            MediatorRegexCreateModel mediatorRegexCreateModel = mapper.Map<MediatorRegexCreateModel>(command);
            mediatorRegexCreateModel.MediatorId = mediatorId;
            var mediatorRegex = await mediatorService.AddMediatorRegexAsync(mediatorRegexCreateModel, false);
            return mapper.Map<MediatorRegexDTO>(mediatorRegex);
        }


        [HttpPut]
        [ProducesResponseType(typeof(MediatorDTO), StatusCodes.Status200OK)]

        public async Task<MediatorDTO> UpdateMediator([FromBody] UpdateMediatorCommand command)
        {
            Mediator mediator = await mediatorService.UpdateMediatorAsync(command.Name.Trim(' '), command.Guid, command.AttachPath, command.NameSpace.Trim(' '), command.EndpointAddressId, command.Reversible, command.SkipProviderErrors, command.Zone, command.RequestTimeout, command.MediatorType, command.UsingVersion);

            return mapper.Map<MediatorDTO>(mediator);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{mediatorId}")]

        public async Task DeleteMediator([FromRoute] Guid mediatorId)
        {
            await mediatorService.DeleteMediatorAsync(mediatorId);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{mediatorId}/regexs/{regexId}")]

        public async Task DeleteMediatorRegex([FromRoute] Guid regexId)
        {
            await mediatorService.DeleteMediatorRegexAsync(regexId);
        }


        [HttpPost("importMediatorFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task ImportMediatorFile([FromForm] ImportFileCommand command)
        {
            string fileString = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
            {
                fileString = await streamReader.ReadToEndAsync();
            }
            await mediatorService.ImportAsync(fileString);
        }


        [HttpPost("transferFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task TransferFile([FromForm] ImportFileCommand command)
        {
            await mediatorService.TransferAsync(command.file);
        }

        [HttpGet("downloadMediatorsFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<FileResult> DownloadMediatorsFile()
        {
            string result = await mediatorService.DownloadAsync();
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }
    }
}