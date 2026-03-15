using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;

namespace PopCapResManager
{
/// <summary> Represents a Resource Group </summary>

public class MResGroup
{
/// <summary> Resource Version </summary>

[JsonPropertyName("version") ]

public uint Version{ get; set; } = 1;

/// <summary> Content Version. </summary>

[JsonPropertyName("content_version") ]

public uint ContentVer{ get; set; } = 1;

/// <summary> Number of Slots </summary>

[JsonPropertyName("slot_count") ]

public uint SlotCount{ get; set; }

/// <summary> Groups of this Res </summary>

[JsonPropertyName("groups") ]

public List<ShellSubGroupData> Groups{ get; set; } = new();

// ctor

public MResGroup()
{
}

// Add Group

public void AddGroup(ShellSubGroupData grp) => Groups.Add(grp);

// Rewrite res slots

public void RewriteSlot()
{
Dictionary<string, uint> map = new();

foreach(var grp in Groups)
{

if(grp.Resources is null)
continue;

foreach(var res in grp.Resources)
{

if(string.IsNullOrEmpty(res.ID) )
continue;

if(!map.TryGetValue(res.ID, out uint assignedSlot) )
{
assignedSlot = SlotCount++;
map[res.ID] = assignedSlot;
}

res.Slot = assignedSlot;
}

}

}

// Build Wrapper for FileInfo

private static MSubGroupWrapper WrapFileInfo(string id, JToken info, bool isArray)
{
var path = ResHelper.ParseJsonPath(info["path"], isArray);
var type = ResHelper.ParseResType(info, true);

var srcPath = ResHelper.ParseJsonPath(info["srcpath"], isArray);
var forceVSize = info["forceOriginalVectorSymbolSize"]?.ToObject<bool?>();

return MSubGroupWrapper.BuildFileInfo(id, path, type, srcPath, forceVSize);
}

// Generate FileInfo

private static ShellSubGroupData GenFileInfo(ExtraInfo composite, MSubGroupData image, bool isArray)
{
ShellSubGroupData fileInfo = new(composite);

var jPacket = image.Packet as dynamic;

if(jPacket.Data is not JObject data) 
return fileInfo;

foreach(var property in data.Properties() )
{
string key = property.Name;

if(property.Value is not JObject jVal) 
continue;

var res = WrapFileInfo(key, jVal, isArray);

fileInfo.AddRes(res);
}

return fileInfo;
}

// Build Wrapper for ImageInfo

private static MSubGroupWrapper WrapImgInfo(string id, JToken info, bool isArray)
{
var path = ResHelper.ParseJsonPath(info["path"], isArray);
var type = ResHelper.ParseResType(info, false);

var dimensions = info["dimension"];

var width = (int)dimensions!["width"]!;
var height = (int)dimensions!["height"]!;

return MSubGroupWrapper.BuildImgInfo(id, path, type, true, true, width, height);
}

// Build Wrapper for SpriteInfo

private static MSubGroupWrapper WrapSpriteInfo(string id, string parent, JToken info, bool isArray)
{
var path = ResHelper.ParseJsonPath(info["path"], isArray);
var type = ResHelper.ParseResType(info, false);

var defaultInfo = info["default"];

var aX = (int)defaultInfo!["ax"]!;
var aY = (int)defaultInfo["ay"]!;
var aW = (int)defaultInfo["aw"]!;
var aH = (int)defaultInfo["ah"]!;

var x = ResHelper.GetNullableInt(defaultInfo["x"] );
var y = ResHelper.GetNullableInt(defaultInfo["y"] );
var cols = (int)defaultInfo["cols"];
var rows = (int)defaultInfo["rows"];

return MSubGroupWrapper.BuildSpriteInfo(id, path, type, parent, aX, aY, aW, aH, x, y, cols, rows);
}

// Generate ImageInfo

private static ShellSubGroupData GenImgInfo(ExtraInfo composite, MSubGroupData image, bool isArray)
{
ShellSubGroupData imgInfo = new(composite, image.Type);
var list = (JObject)image.Packet!;

foreach(var property in list.Properties() )
{
string key = property.Name;

if(property.Value is not JObject jVal)
continue;

var res = WrapImgInfo(key, jVal, isArray);
imgInfo.AddRes(res);

var data = (JObject)jVal["data"];

if(data is null)
continue;

foreach(var spriteProp in data.Properties() )
{
string spriteName = spriteProp.Name;

if(spriteProp.Value is not JObject spriteObj)
continue;

var spriteInfo = WrapSpriteInfo(spriteName, key, spriteObj, isArray);

imgInfo.AddRes(spriteInfo);
}

}

return imgInfo;
}

// Generate CompositeInfo

private static ShellSubGroupData GenComposite(string id, GroupMap composite)
{
ShellSubGroupData compositeInfo = new(id);

foreach(var kvp in composite.SubGroup)
{
SubGroupWrapper subGroup = new(kvp.Key, kvp.Value.Type);

compositeInfo.AddSubGroup(subGroup);
}

return compositeInfo;
}

// Get Composite Group

private static ShellSubGroupData GetCompositeGroup(string name, MSubGroupData subGroup, bool isArray)
{
var type = subGroup.Type;
ExtraInfo extra = new(name, type);

if(type is not null and not "0")
return GenImgInfo(extra, subGroup, isArray);

return GenFileInfo(extra, subGroup, isArray);
}

// Convert Composite Res

private static void ConvertComposite(string name, GroupMap grp, MResGroup resGroup, bool isArray)
{
var compositeInfo = GenComposite(name, grp);
resGroup.AddGroup(compositeInfo);

foreach(var entry in grp.SubGroup)
{
var subInfo = GetCompositeGroup(entry.Key, entry.Value, isArray);

resGroup.AddGroup(subInfo);
}

}

// Convert Simple Res

private static void ConvertSimple(string name, GroupMap grp, MResGroup resGroup, bool isArray)
{

foreach(var entry in grp.SubGroup)
{
var subGroup = entry.Value;
ExtraInfo extra = new(entry.Key, subGroup.Type);

var fileInfo = GenFileInfo(extra, subGroup, isArray);
resGroup.AddGroup(fileInfo);
}

}

// Convert ResGroup from ResInfo

public static MResGroup FromResInfo(ResInfo resInfo)
{
bool isArray = resInfo.ExpandPath == PathType.Array;
MResGroup resGroup = new();

foreach(var composite in resInfo.Groups)
{
string name = composite.Key;
GroupMap grp = composite.Value;

if(grp.IsComposite)
ConvertComposite(name, grp, resGroup, isArray);

else
ConvertSimple(name, grp, resGroup, isArray);

}

resGroup.RewriteSlot();

return resGroup;
}

// Split Composite Group

private static void SplitComposite(string parentDir, ShellSubGroupData grp)
{

foreach(var subGroup in grp.SubGroups ?? [])
{
string filePath = Path.Combine(parentDir, subGroup.ID, ".json");
using var subStream = FileManager.OpenWrite(filePath);

JsonSerializer.SerializeObject(subGroup, subStream, SubGroupWrapper.Context);
}

}

// Split Simple Res

private static void SplitSimple(string parentDir, ShellSubGroupData grp)
{

foreach(var res in grp.Resources ?? [])
{
string resName = ResHelper.GetResName(res.Path, res.Slot);

var filePath = Path.Combine(parentDir, resName, ".json");
using var resStream = FileManager.OpenWrite(filePath);

JsonSerializer.SerializeObject(res, resStream, MSubGroupWrapper.Context);
}

}

// Split Res into smaller files

public void Split(string outputDir)
{

foreach(var grp in Groups)
{
string parentName = grp.Parent ?? string.Empty;
var parentDir = Path.Combine(outputDir, grp.Type.ToString(), $"[{grp.Res}]", parentName, grp.ID);

if(grp.Type == SubGroupType.composite)
SplitComposite(parentDir, grp);

else
SplitSimple(parentDir, grp);

}

}

// Merge Composite Group

private static void MergeComposite(string resDir, ShellSubGroupData grp)
{
grp.SubGroups = new();

foreach(var file in Directory.EnumerateFiles(resDir, "*.json") )
{
using var subStream = FileManager.OpenRead(file);
var subGroup = JsonSerializer.DeserializeObject<SubGroupWrapper>(subStream, SubGroupWrapper.Context);

grp.AddSubGroup(subGroup);
}

}

// Merge Simple Group

private static void MergeSimple(string resDir, ShellSubGroupData grp)
{
grp.Resources = new();

foreach(var file in Directory.EnumerateFiles(resDir, "*.json") )
{
using var wStream = FileManager.OpenRead(file);
var wrapper = JsonSerializer.DeserializeObject<MSubGroupWrapper>(wStream, MSubGroupWrapper.Context);

grp.AddRes(wrapper);
}

}

// Merge res

public static MResGroup Merge(string inputDir)
{
MResGroup resGroup = new();

foreach(var typeDir in Directory.EnumerateDirectories(inputDir) )
{

if(!Enum.TryParse<SubGroupType>(Path.GetFileName(typeDir), out var type) )
continue;

foreach(var groupDir in Directory.EnumerateDirectories(typeDir) )
{
string resName = Path.GetFileName(groupDir).Trim('[', ']');

foreach(var parentDir in Directory.EnumerateDirectories(groupDir) )
{
string parentName = Path.GetFileName(parentDir);

foreach(var resDir in Directory.EnumerateDirectories(parentDir) )
{
string groupId = Path.GetFileName(resDir);
ShellSubGroupData grp = new(type, groupId, parentName, resName);

if(type == SubGroupType.composite)
MergeComposite(resDir, grp);

else
MergeSimple(resDir, grp);

resGroup.AddGroup(grp);
}

}

}

}

resGroup.RewriteSlot();

return resGroup;
}

public static readonly JsonSerializerContext Context = new NewResContext(JsonSerializer.Options);
}

// Context for serialization

[JsonSerializable(typeof(SubGroupWrapper) ) ]
[JsonSerializable(typeof(List<SubGroupWrapper>) ) ]

[JsonSerializable(typeof(MSubGroupWrapper) ) ]
[JsonSerializable(typeof(List<MSubGroupWrapper>) ) ]

[JsonSerializable(typeof(ShellSubGroupData) ) ]
[JsonSerializable(typeof(List<ShellSubGroupData>) ) ]

[JsonSerializable(typeof(MResGroup) ) ]

public partial class NewResContext : JsonSerializerContext
{
}

}