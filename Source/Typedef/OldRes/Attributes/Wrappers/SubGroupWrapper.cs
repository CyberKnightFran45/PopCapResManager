using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Wrapper for SubGroup data </summary>

public class SubGroupWrapper
{
/// <summary> SubGroup ID. </summary>

[JsonPropertyName("id") ]

public string ID{ get; set; } = string.Empty;

/// <summary> Res name </summary>

[JsonPropertyName("res") ]

public string Res{ get; set; } = string.Empty;

// ctor

public SubGroupWrapper()
{
}

// ctor 2

public SubGroupWrapper(string id, string res)
{
ID = id;
Res = res;
}

public static readonly JsonSerializerContext Context = new SubWrapperContext(JsonSerializer.Options);
}

// Context for serialization

[JsonSerializable(typeof(SubGroupWrapper) ) ]

public partial class SubWrapperContext : JsonSerializerContext
{
}

}