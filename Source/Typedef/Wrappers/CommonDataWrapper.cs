using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Wrapper for CommonData </summary>

public class CommonDataWrapper
{
/// <summary> Res type </summary>

[JsonPropertyName("type") ]

public ResType Type{ get; set; }

/** <summary> SourcePath for this SubGroup </summary>

<remarks> This field can be an Array or a String. </remarks> */

[JsonPropertyName("path") ]

public object Path{ get; set; }

/// <summary> Wheter to force Original Vector SymbolSize or not </summary>

[JsonPropertyName("forceOriginalVectorSymbolSize") ]

public bool? ForceOriginalVSize{ get; set; }

/** <summary> SourcePath for this SubGroup </summary>

<remarks> This field can be an Array or a String. </remarks> */

[JsonPropertyName("srcpath") ]

public object SourcePath{ get; set; }

// ctor

public CommonDataWrapper()
{
}

// ctor 2

public CommonDataWrapper(ResType type, object path, bool? forceVSize, object srcPath)
{
Type = type;

Path = path;
SourcePath = srcPath;

ForceOriginalVSize = forceVSize;
}

}

}