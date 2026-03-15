using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Sprite data model </summary>

public class SpriteData
{
/// <summary> Sprite type </summary>

[JsonPropertyName("type") ]

public ResType Type{ get; set; }

/** <summary> Path to this Atlas </summary>

<remarks> This field can be an Array or a String. </remarks> */

[JsonPropertyName("path") ]

public object Path{ get; set; }

/// <summary> Default SpriteData. </summary>

[JsonPropertyName("default") ]

public DefaultProperty Default{ get; set; }

// ctor

public SpriteData()
{
}

// ctor 2

public SpriteData(ResType type, object path, DefaultProperty defaultInfo)
{
Type = type;

Path = path;
Default = defaultInfo;
}

}

}