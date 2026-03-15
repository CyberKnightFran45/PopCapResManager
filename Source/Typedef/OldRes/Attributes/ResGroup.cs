using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> ResGroup data model </summary>

public class ResGroup
{
/// <summary> Resource Version </summary>

[JsonPropertyName("version") ]

public uint Version{ get; set; } = 1;

/// <summary> Content Version </summary>

[JsonPropertyName("content_version") ]

public uint ContentVer{ get; set; } = 1;

/// <summary> Number of Slots </summary>

[JsonPropertyName("slot_count") ]

public uint SlotCount{ get; set; }

/// <summary> Groups of this Res </summary>

[JsonPropertyName("groups") ]

public List<SubGroupData> Groups{ get; set; } = new();

// ctor

public ResGroup()
{
}

}

}