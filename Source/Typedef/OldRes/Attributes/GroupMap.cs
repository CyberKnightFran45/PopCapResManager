using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> GroupMap data model </summary>

public class GroupMap
{
/// <summary> Determines if the Resource is Composite or not. </summary>

[JsonPropertyName("is_composite") ]

public bool IsComposite{ get; set; }

/// <summary> SubGroups mapped by Name </summary>

[JsonPropertyName("subgroup") ]

public Dictionary<string, MSubGroupData> SubGroup{ get; set; } = new();

// ctor

public GroupMap()
{
}

// ctor 2

public GroupMap(bool isComposite)
{
IsComposite = isComposite;
SubGroup = new();
}

// ctor 3

public GroupMap(bool isComposite, Dictionary<string, MSubGroupData> subGroup)
{
IsComposite = isComposite;
SubGroup = subGroup;
}

}

}