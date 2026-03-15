using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Default property for SpriteData </summary>

public class DefaultProperty
{
/// <summary> X Coordinate for Atlas SubGroup </summary>

[JsonPropertyName("ax") ]

public int? AtlasX{ get; set; }

/// <summary> Y Coordinate for Atlas SubGroup </summary>

[JsonPropertyName("ay") ]

public int? AtlasY{ get; set; }

/// <summary> Atlas Width </summary>

[JsonPropertyName("aw") ]

public uint? AtlasWidth{ get; set; }

/// <summary> Atlas Height </summary>

[JsonPropertyName("ah") ]

public uint? AtlasHeight{ get; set; }

/// <summary> X Coordinate </summary>

[JsonPropertyName("x") ]

public int? X{ get; set; }

/// <summary> Y Coordinate </summary>

[JsonPropertyName("y") ]

public int? Y{ get; set; }

/// <summary> Number of Columns </summary>

[JsonPropertyName("cols") ]

public int? Columns{ get; set; }

/// <summary> Number of Rows </summary>

[JsonPropertyName("rows") ]

public int? Rows{ get; set; }

// ctor

public DefaultProperty()
{
}

// ctor 2

public DefaultProperty(MSubGroupWrapper info)
{
AtlasX = (int)info.AtlasX!;
AtlasY = (int)info.AtlasY!;

AtlasHeight = (uint)info.AtlasHeight!;
AtlasWidth = (uint)info.AtlasWidth!;

X = info.X ?? 0;
Y = info.Y ?? 0;

Columns = info.Columns;
Rows = info.Rows;
}

}

}