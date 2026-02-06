using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment;

public class NexusSearchComponentRoot
{
    public List<NexusComponent> Items { get; set; }
    public string ContinuationToken { get; set; }
}

public class NexusComponent
{
    public string Id { get; set; }
    public string Repository { get; set; }
    public string Format { get; set; }
    public string Group { get; set; }
    public string Name { get; set; }
    public DateTime? _LastModified { get { return Assets.FirstOrDefault()?.LastModified; } }
    public long? _FileSize { get { return Assets.FirstOrDefault()?.FileSize; } }
    public List<NexusComponentAsset> Assets { get; set; }
}

public class NexusComponentAsset
{
    public string DownloadUrl { get; set; }
    public string Path { get; set; }
    public string Id { get; set; }
    public string ContentType { get; set; }
    public DateTime LastModified { get; set; }
    public long FileSize { get; set; }
}
