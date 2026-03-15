using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> SubGroup data model </summary>

public class MSubGroupData
{
/// <summary> SubGroup Type. </summary>

[JsonPropertyName("type") ]

public string Type{ get; set; }

/// <summary> Json packet (must be solved dynamically) </summary>

[JsonPropertyName("packet") ]

public object Packet{ get; set; }

// ctor

public MSubGroupData()
{
}

// ctor2

public MSubGroupData(object packet)
{
Packet = packet;
}

// ctor3

public MSubGroupData(string type, object packet)
{
Type = type;
Packet = packet;
}

public static readonly JsonSerializerContext Context = new MSubDataContext(JsonSerializer.Options);
}

// Context for serialization

[JsonSerializable(typeof(MSubGroupData) ) ]

public partial class MSubDataContext : JsonSerializerContext
{
}

}