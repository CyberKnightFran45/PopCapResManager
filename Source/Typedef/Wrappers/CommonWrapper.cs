using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Generic wrapper for ResInfo </summary>

public class CommonWrapper
{
/// <summary> Res type </summary>

[JsonPropertyName("type") ]

public ResType Type{ get; set; }

/// <summary> Collection of entries </summary>

[JsonPropertyName("data") ]

public Dictionary<string, CommonDataWrapper> Data = new();

// ctor

public CommonWrapper()
{
}

// ctor 2

public CommonWrapper(ResType type, Dictionary<string, CommonDataWrapper> data)
{
Type = type;
Data = data;
}

}

}