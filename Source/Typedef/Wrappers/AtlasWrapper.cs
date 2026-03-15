using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Wrapper for Atlas properties </summary>

public class AtlasWrapper
{
/// <summary> Atlas type </summary>

[JsonPropertyName("type") ]

public ResType Type{ get; set; }

/** <summary> Path to this Atlas </summary>

<remarks> This field can be an Array or a String. </remarks> */

[JsonPropertyName("path") ]

public object Path{ get; set; }

/// <summary> Atlas dimensions </summary>

[JsonPropertyName("dimension") ]

public Dimension Dimensions{ get; set; }

/// <summary> Additional data (must be handled dynamically) </summary>

[JsonPropertyName("data") ]

public object Data{ get; set; }

// ctor

public AtlasWrapper()
{
}

// ctor 2

public AtlasWrapper(ResType type, object path, uint width, uint height)
{
Type = type;
Path = path;

Dimensions = new(width, height);
Data = new Dictionary<string, SpriteData>();
}

}

}