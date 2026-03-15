using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> SubGroup data model </summary>

public class SubGroupData
{
/// <summary> SubGroup ID </summary>

[JsonPropertyName("id") ]

public string ID{ get; set; }

/// <summary> SubGroup Type </summary>

[JsonPropertyName("type") ]

public string Type{ get; set; }

/// <summary> Parent SubGroup </summary>

[JsonPropertyName("parent") ]

public string Parent{ get; set; }

/// <summary> Resource name </summary>

[JsonPropertyName("res") ]

public string Res{ get; set; }

/// <summary> Inner Groups </summary>

[JsonPropertyName("subgroups") ]

public List<SubGroupWrapper> SubGroups{ get; set; } = new();

/// <summary> Resources for this Group </summary>

[JsonPropertyName("resources") ]

public List<MSubGroupWrapper> Resources{ get; set; } = new();

// ctor

public SubGroupData()
{
}

}

}