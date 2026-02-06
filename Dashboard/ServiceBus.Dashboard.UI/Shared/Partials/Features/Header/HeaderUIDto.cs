using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using ServiceBus.Dashboard.UI.Infra;
using Spring.Objects.Factory.Attributes;
using System.ComponentModel;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Header;
public class HeaderUIDto
{
    public int? Id { get; set; }
    public HeaderUIType HeaderUIType { get; set; }
    [Required]
    public string HeaderName { get; set; }
    public string HeaderNewName { get; set; }
    public string Value { get; set; }
    public bool IsActive { get; set; }
    public int? ModuleId { get; set; }
    public int? ModuleApiId { get; set; }
    public Guid? ModuleApiStepId { get; set; }
    public EntityStatus EntityStatus { get; set; }
}

public class HeaderUIDtoTools
{
    public static List<HeaderUIDto> Convert(ModuleHeaderDTO moduleHeaderDTO)
    {
        List<HeaderUIDto> moduleHeaders = new();
        moduleHeaders.AddRange(moduleHeaderDTO.Transform.Select(m => new HeaderUIDto
        {
            HeaderName = m.HeaderType == HeaderType.Output ? m.IncomingName : m.OutgoingName,
            HeaderNewName = m.HeaderType == HeaderType.Output ? m.OutgoingName : m.IncomingName,
            HeaderUIType = m.HeaderType == HeaderType.Output ? HeaderUIType.Outgoing : HeaderUIType.Incoming,
            Id = m.Id,
            IsActive = m.IsActive,
            ModuleApiId = m.ModuleApiId,
            ModuleApiStepId = m.ModuleApiStepId,
            ModuleId = m.ModuleId,
            EntityStatus = EntityStatus.Unchanged
        }));

        moduleHeaders.AddRange(moduleHeaderDTO.Static.Select(m => new HeaderUIDto
        {
            HeaderName = m.OutgoingName,
            HeaderNewName = m.OutgoingName,
            HeaderUIType = HeaderUIType.Static,
            Id = m.Id,
            IsActive = m.IsActive,
            ModuleApiId = m.ModuleApiId,
            ModuleApiStepId = m.ModuleApiStepId,
            ModuleId = m.ModuleId,
            Value = m.Value,
            EntityStatus = EntityStatus.Unchanged
        }));

        moduleHeaders.AddRange(moduleHeaderDTO.System.Select(m => new HeaderUIDto
        {
            HeaderName = m.SystemHeaderType.ToString(),
            HeaderNewName = m.OutgoingName,
            HeaderUIType = HeaderUIType.System,
            Id = m.Id,
            IsActive = m.IsActive,
            ModuleApiId = m.ModuleApiId,
            ModuleApiStepId = m.ModuleApiStepId,
            ModuleId = m.ModuleId,
            EntityStatus = EntityStatus.Unchanged
        }));

        return moduleHeaders;
    }

    public static UpdateModuleHeadersCommand Convert(int? moduleId, int? moduleApiId, Guid? moduleApiStepId, List<HeaderUIDto> headerUIDto)
    {
        UpdateModuleHeadersCommand command = new();
        if (moduleId.HasValue)
            command.Ids = new HeaderIdsModel { ModuleId = moduleId.Value };
        else if (moduleApiId.HasValue)
            command.Ids = new HeaderIdsModel { ModuleApiId = moduleApiId.Value };
        else if (moduleApiStepId.HasValue)
            command.Ids = new HeaderIdsModel { ModuleApiStepId = moduleApiStepId.Value };

        command.System.AddRange(headerUIDto.Where(m => m.HeaderUIType == HeaderUIType.System).Select(m => GetSystemHeaderUpdateDTO(m)));
        command.Static.AddRange(headerUIDto.Where(m => m.HeaderUIType == HeaderUIType.Static).Select(m => GetStaticHeaderUpdateDTO(m)));
        command.Transform.AddRange(headerUIDto.Where(m => m.HeaderUIType == HeaderUIType.Outgoing || m.HeaderUIType == HeaderUIType.Incoming).Select(m => GetTransformHeaderUpdateDTO(m)));

        return command;
    }

    public static void AddItem(UpdateModuleHeadersCommand current, HeaderUIDto headerUIDto)
    {
        headerUIDto.EntityStatus = EntityStatus.Added;
        if (headerUIDto.HeaderUIType == HeaderUIType.System)
            current.System.Add(GetSystemHeaderUpdateDTO(headerUIDto));
        if (headerUIDto.HeaderUIType == HeaderUIType.Static)
            current.Static.Add(GetStaticHeaderUpdateDTO(headerUIDto));
        if (headerUIDto.HeaderUIType == HeaderUIType.Incoming || headerUIDto.HeaderUIType == HeaderUIType.Outgoing)
            current.Transform.Add(GetTransformHeaderUpdateDTO(headerUIDto));
    }

    public static void EditItem(UpdateModuleHeadersCommand current, HeaderUIDto headerUIDto)
    {
        headerUIDto.EntityStatus = EntityStatus.Modified;

        if (headerUIDto.Id.HasValue)
        {
            if (headerUIDto.HeaderUIType == HeaderUIType.System)
            {
                current.System.RemoveAll(m => m.Id == headerUIDto.Id.Value);
                current.System.Add(GetSystemHeaderUpdateDTO(headerUIDto));
            }
            if (headerUIDto.HeaderUIType == HeaderUIType.Static)
            {
                current.Static.RemoveAll(m => m.Id == headerUIDto.Id.Value);
                current.Static.Add(GetStaticHeaderUpdateDTO(headerUIDto));
            }
            if (headerUIDto.HeaderUIType == HeaderUIType.Incoming || headerUIDto.HeaderUIType == HeaderUIType.Outgoing)
            {
                current.Transform.RemoveAll(m => m.Id == headerUIDto.Id.Value);
                current.Transform.Add(GetTransformHeaderUpdateDTO(headerUIDto));
            }
        }
    }

    public static void RemoveItem(UpdateModuleHeadersCommand current, HeaderUIDto headerUIDto)
    {
        headerUIDto.EntityStatus = EntityStatus.Deleted;
        if (headerUIDto.Id.HasValue)
        {
            if (headerUIDto.HeaderUIType == HeaderUIType.System)
            {
                current.System.RemoveAll(m => m.Id == headerUIDto.Id.Value);
                current.System.Add(GetSystemHeaderUpdateDTO(headerUIDto));
            }
            if (headerUIDto.HeaderUIType == HeaderUIType.Static)
            {
                current.Static.RemoveAll(m => m.Id == headerUIDto.Id.Value);
                current.Static.Add(GetStaticHeaderUpdateDTO(headerUIDto));
            }
            if (headerUIDto.HeaderUIType == HeaderUIType.Incoming || headerUIDto.HeaderUIType == HeaderUIType.Outgoing)
            {
                current.Transform.RemoveAll(m => m.Id == headerUIDto.Id.Value);
                current.Transform.Add(GetTransformHeaderUpdateDTO(headerUIDto));
            }
        }
    }

    private static SystemHeaderUpdateDTO GetSystemHeaderUpdateDTO(HeaderUIDto m)
    {
        return new SystemHeaderUpdateDTO
        {
            Id = m.Id.HasValue ? m.Id.Value : 0,
            IsActive = m.IsActive,
            OutgoingName = m.HeaderNewName ?? m.HeaderName,
            SystemHeaderType = CommonTools.GetEnumOfString<SystemHeaderType>(m.HeaderName),
            EntityStatus = m.EntityStatus,
        };
    }

    private static TransformHeaderUpdateDTO GetTransformHeaderUpdateDTO(HeaderUIDto m)
    {
        if (m.HeaderUIType == HeaderUIType.Outgoing)
            return new TransformHeaderUpdateDTO
            {
                Id = m.Id.HasValue ? m.Id.Value : 0,
                IsActive = m.IsActive,
                IncomingName = m.HeaderName,
                OutgoingName = m.HeaderNewName,
                HeaderType = HeaderType.Output,
                EntityStatus = m.EntityStatus,
            };

        return new TransformHeaderUpdateDTO
        {
            Id = m.Id.HasValue ? m.Id.Value : 0,
            IsActive = m.IsActive,
            IncomingName = m.HeaderNewName,
            OutgoingName = m.HeaderName,
            HeaderType = HeaderType.Input,
            EntityStatus = m.EntityStatus,
        };
    }

    private static StaticHeaderUpdateDTO GetStaticHeaderUpdateDTO(HeaderUIDto m)
    {
        return new StaticHeaderUpdateDTO
        {
            Id = m.Id.HasValue ? m.Id.Value : 0,
            IsActive = m.IsActive,
            OutgoingName = m.HeaderName,
            Value = m.Value,
            EntityStatus = m.EntityStatus,
        };
    }
}

public enum HeaderUIType
{
    [Description("هدر تبدیل ورودی")]
    Incoming,
    [Description("هدر تبدیل خروجی")]
    Outgoing,
    [Description("هدر سیستم")]
    System,
    [Description("هدر ثابت")]
    Static,
}
