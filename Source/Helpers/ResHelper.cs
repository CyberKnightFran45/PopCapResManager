using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;

namespace PopCapResManager
{
/// <summary> Helper for ResGroups </summary>

public static class ResHelper
{
// Handle Null Tokens

[MethodImpl(MethodImplOptions.AggressiveInlining) ]

public static int? GetNullableInt(JToken token)
{

if(token is null)
return null;

var val = (int)token;

return val != 0 ? val : null;
}

// Parse json path

public static object ParseJsonPath(JToken property, bool isArray)
{

if(property is null)
return null;

return isArray ? property : string.Join('\\', property);
}

// Encode json path

public static object EncodeJsonPath(object path, bool isArray)
{

if(path is null)
return null;

return isArray ? path : (path as string)?.Split('\\');
}

// Parse ResType

public static ResType ParseResType(JToken info, bool forFile)
{
string node = info["type"]!.ToString();

if(Enum.TryParse<ResType>(node, out var parsed) )
return parsed;

return forFile ? ResType.File : ResType.Image;
}

// Get Res Name

public static string GetResName(object path, uint slot)
{

return path switch
{
string[] arr => arr.LastOrDefault(),
string str => Path.GetFileNameWithoutExtension(str),
_ => $"Res#{slot}"
};

}

}

}