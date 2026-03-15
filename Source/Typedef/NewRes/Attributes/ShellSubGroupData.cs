using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> SubGroupShell data Model </summary>

public class ShellSubGroupData
{
/// <summary> SubGroup Type </summary>

[JsonPropertyName("type") ]

public SubGroupType Type{ get; set; }

/// <summary> SubGroup ID </summary>

[JsonPropertyName("id") ]

public string ID{ get; set; } = string.Empty;

/// <summary> Res name </summary>

[JsonPropertyName("res") ]

public string Res{ get; set; }

/// <summary> Parent name </summary>

[JsonPropertyName("parent") ]

public string Parent{ get; set; }

/// <summary> List of inner SubGroups </summary>

[JsonPropertyName("subgroups") ]

public List<SubGroupWrapper> SubGroups{ get; set; }

/// <summary> List of Resources </summary>

[JsonPropertyName("resources") ]

public List<MSubGroupWrapper> Resources{ get; set; }

// ctor

public ShellSubGroupData()
{
Type = SubGroupType.simple;
}

// ctor 2

public ShellSubGroupData(string id)
{
Type = SubGroupType.composite;

ID = id;
SubGroups = new();
}

// ctor 3

public ShellSubGroupData(SubGroupType type, string id, string parent, string res)
{
Type = type;
ID = id;

Parent = parent;
Res = res;

Resources = new();
}

// ctor 4

public ShellSubGroupData(ExtraInfo composite)
{
Type = SubGroupType.simple;
ID = composite.ID;

Parent = composite.Parent;
Resources = new();
}

// ctor 5

public ShellSubGroupData(ExtraInfo composite, string res) : 
this(SubGroupType.simple, composite.ID, composite.Parent, res)
{
}

// Add Res

public void AddRes(MSubGroupWrapper res)
{
Resources ??= new();

Resources.Add(res);
}

// Add SubGroup

public void AddSubGroup(SubGroupWrapper subGroup)
{
SubGroups ??= new();

SubGroups.Add(subGroup);
}

}

}