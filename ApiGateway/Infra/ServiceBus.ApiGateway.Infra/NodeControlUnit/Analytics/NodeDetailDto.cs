using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit.Analytics;

public record NodeDetailDto
{
    public string NodeKey { get; set; }
    public DateTime StartProcessingDateTime { get; set; }
    public string OsName { get; set; }
    public string OsVersion { get; set; }
    public string Ip { get; set; }
    public QueueExecutorZone Zone { get; set; }
    public string PcName { get; set; }
    public string AppVersion { get; set; }
    public long RamUsage { get; set; }
    public long CpuUsage { get; set; }
    public long DiskUsage { get; set; }
    public NodeType NodeType { get; set; }
    public DateTime LastUpdateDateTime { get; set; }
    public DateTime? LastSettingUpdateDateTime { get; set; }
    public bool ProcessingLocked { get; set; }
    public string WebServerSiteName { get; set; }
    public string ServerUsername { get; set; }
    public string ServerPassword { get; set; }
    public ConcurrentDictionary<string, RequestDetailDto> Requests { get; set; } = new();
    public Dictionary<string, string> Options { get; set; } = new();
}
