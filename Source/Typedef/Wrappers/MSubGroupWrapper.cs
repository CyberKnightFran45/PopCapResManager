using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Wrapper for SubGroup data </summary>

public class MSubGroupWrapper
{
/// <summary> SubGroup Type. </summary>

[JsonPropertyName("type") ]

public ResType Type{ get; set; }

/// <summary> SubGroup Slot </summary>

[JsonPropertyName("slot") ]

public uint Slot{ get; set; }

/// <summary> SubGroup ID </summary>

[JsonPropertyName("id") ]

public string ID{ get; set; } = string.Empty;

/** <summary> SubGroup Path </summary>

<remarks> This field can be an Array or a String. </remarks> */

[JsonPropertyName("path") ]

public object Path{ get; set; }

/// <summary> Determines if the SubGroup is an Atlas Image or not </summary>

[JsonPropertyName("atlas") ]

public bool? IsAtlas{ get; set; }

/// <summary> Wheter to use this Wrapper in Runtime or not </summary>

[JsonPropertyName("runtime") ]

public bool? Runtime{ get; set; }

/// <summary> X Coordinate </summary>

[JsonPropertyName("x") ]

public int? X{ get; set; }

/// <summary> Y Coordinate. </summary>

[JsonPropertyName("y") ]

public int? Y{ get; set; }

/// <summary> Number of Columns </summary>

[JsonPropertyName("cols") ]

public int? Columns{ get; set; }

/// <summary> Number of Rows </summary>

[JsonPropertyName("rows") ]

public int? Rows{ get; set; }

/// <summary> Parent SubGroup </summary>

[JsonPropertyName("parent") ]

public string Parent{ get; set; }

/// <summary> X Coordinate for Atlas SubGroup </summary>

[JsonPropertyName("ax") ]

public int? AtlasX{ get; set; }

/// <summary> Y Coordinate for Atlas SubGroup </summary>

[JsonPropertyName("ay") ]

public int? AtlasY{ get; set; }

/// <summary> Atlas Width </summary>

[JsonPropertyName("aw") ]

public int? AtlasWidth{ get; set; }

/// <summary> Atlas Height </summary>

[JsonPropertyName("ah") ]

public int? AtlasHeight{ get; set; }

/// <summary> SubGroup Width </summary>

[JsonPropertyName("width") ]

public int? Width{ get; set; }

/// <summary> SubGroup Height </summary>

[JsonPropertyName("height") ]

public int? Height{ get; set; }

/// <summary> Wheter to force Original Vector Symbol Size </summary>

[JsonPropertyName("forceOriginalVectorSymbolSize") ]

public bool? ForceOriginalVSize{ get; set; }

/** <summary> SourcePath to this SubGroup. </summary>

<remarks> This field can be an Array or a String. </remarks> */

[JsonPropertyName("srcpath") ]

public object SourcePath{ get; set; }

// ctor

public MSubGroupWrapper()
{
}


// Build file info

public static MSubGroupWrapper BuildFileInfo(string id, object path, ResType type,
                                             object srcPath, bool? forceVSize)
{

return new()
{
ID = id,
Type = type,

Path = path,
SourcePath = srcPath,

ForceOriginalVSize = forceVSize,
};

}

// Build image info

public static MSubGroupWrapper BuildImgInfo(string id, object path, ResType type,
                                            bool isAtlas, bool runtime,
                                            int width, int height)
{

return new()
{
ID = id,

Type = type,
Path = path,

IsAtlas = isAtlas,
Runtime = runtime,

Width = width,
Height = height,
};

}

// Build Sprite info

public static MSubGroupWrapper BuildSpriteInfo(string id, object path, ResType type, string parent,
                                               int aX, int aY, int aWidth, int aHeight,
						                       int? x, int? y, int cols, int rows)
{

return new()
{
ID = id,
Type = type,

Parent = parent,
Path = path,

AtlasX = aX,
AtlasY = aY,
AtlasWidth = aWidth,
AtlasHeight = aHeight,

X = x,
Y = y,
Columns = cols,
Rows = rows,
};

}

public static readonly JsonSerializerContext Context = new MSubWrapperContext(JsonSerializer.Options);
}

// Context for serialization

[JsonSerializable(typeof(MSubGroupWrapper) ) ]

public partial class MSubWrapperContext : JsonSerializerContext
{
}

}