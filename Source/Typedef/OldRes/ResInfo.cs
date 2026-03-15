using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> ResInfo schema used in some PopCap games like PvZ 2 </summary>

public class ResInfo
{
/// <summary> PathType to use </summary>

[JsonPropertyName("expand_path") ]

public PathType ExpandPath{ get; set; }

/// <summary> Groups mapped by name </summary>

[JsonPropertyName("groups") ]

public Dictionary<string, GroupMap> Groups{ get; set; } = new();

// ctor

public ResInfo()
{
}

// ctor2

public ResInfo(PathType pStyle)
{
ExpandPath = pStyle;
}

// Filter children by ParentID

private static Dictionary<string, List<MSubGroupWrapper>> FilterChildByParent(List<MSubGroupWrapper> res)
{

return res.Where(r => r.Parent is not null)
          .GroupBy(r => r.Parent!)
          .ToDictionary(g => g.Key, g => g.ToList() );

}

// Build Wrapper for Atlas

private static AtlasWrapper WrapAtlasInfo(MSubGroupWrapper info, bool isArray)
{
var path = ResHelper.EncodeJsonPath(info.Path, isArray);

var width = (uint)info.Width!;
var height = (uint)info.Height!;

return new(info.Type, path, width, height);
}

// Build Wrapper for SpriteData

private static SpriteData WrapSpriteData(MSubGroupWrapper info, bool isArray)
{
var path = ResHelper.EncodeJsonPath(info.Path, isArray);
DefaultProperty defaultInfo = new(info);

return new(info.Type, path, defaultInfo);
}

// Generate AtlasData

private static MSubGroupData GenAtlasData(SubGroupData subGroup, bool isArray)
{
var resources = subGroup.Resources ?? [];

var childrenByParentId = FilterChildByParent(resources);
var atlases = resources.Where(r => r.IsAtlas == true);

Dictionary<string, AtlasWrapper> packet = new();

foreach(var res in atlases)
{
string currID = res.ID;
var atlas = WrapAtlasInfo(res, isArray);

if(childrenByParentId.TryGetValue(currID, out var children) )
{

foreach(var child in children)
{
var atlasData = (Dictionary<string, SpriteData>)atlas.Data;

atlasData[child.ID] = WrapSpriteData(child, isArray);
}

}

packet[currID] = atlas;
}

return new(subGroup.Res, packet);
}

// Build Wrapper for CommonData

private static CommonDataWrapper WrapData(MSubGroupWrapper info, bool isArray)
{
var path = ResHelper.EncodeJsonPath(info.Path, isArray);
var srcPath = ResHelper.EncodeJsonPath(info.SourcePath, isArray);

return new(info.Type, path, info.ForceOriginalVSize, srcPath);
}

// Generate CommonData

private static MSubGroupData GenCommonData(SubGroupData subGroup, bool isArray)
{
Dictionary<string, CommonDataWrapper> wrapperData = new();

foreach(var res in subGroup.Resources ?? [])
wrapperData[res.ID] = WrapData(res, isArray);

CommonWrapper packet = new(ResType.File, wrapperData);

return new(packet);
}

// Get Composite Group

private static MSubGroupData GetCompositeGroup(string name, SubGroupData resGroup, bool isArray)
{

if(name is not null and not "0")
return GenAtlasData(resGroup, isArray);

return GenCommonData(resGroup, isArray);
}

// Convert Composite Res

private static void ConvertComposite(SubGroupData grp, ResInfo resInfo, bool isArray)
{
Dictionary<string, MSubGroupData> subGroupDict = new();

foreach(var entry in grp.SubGroups)
{
var target = resInfo.Groups.First(m => m.Key == entry.ID);

subGroupDict[entry.ID] = GetCompositeGroup(entry.Res, grp, isArray);
}

resInfo.Groups[grp.ID] = new(true, subGroupDict);
}

// Convert simple res

private static void ConvertSimple(SubGroupData grp, ResInfo resInfo, bool isArray)
{
Dictionary<string, MSubGroupData> subGroupDict = new();
var groupInfo =  GenCommonData(grp, isArray);

subGroupDict.Add(grp.ID, groupInfo);	
	
resInfo.Groups[grp.ID] = new(false, subGroupDict);
}

/// <summary> Converts ResGroup to ResInfo </summary>

public static ResInfo FromResGroup(ResGroup resGroup, PathType pStyle)
{
bool isArray = pStyle == PathType.Array;
ResInfo resInfo = new(pStyle);

foreach(var grp in resGroup.Groups)
{

if(grp.SubGroups is not null)
ConvertComposite(grp, resInfo, isArray); 

if(grp.Parent is null && grp.Resources is not null)
ConvertSimple(grp, resInfo, isArray); 

}

return resInfo;
}

// Split Res into smaller files

public void Split(string outputDir)
{

foreach(var groupEntry in Groups)
{
var grp = groupEntry.Value;

foreach(var subEntry in grp.SubGroup)
{
var subGroup = subEntry.Value;
var filePath = Path.Combine(outputDir, $"[{groupEntry.Key}]", subGroup.Type, subEntry.Key, ".json");

using var subStream = FileManager.OpenWrite(filePath);
JsonSerializer.SerializeObject(subGroup, subStream);
}

}

}

// Merge res

public static ResInfo Merge(string inputDir)
{
ResInfo resInfo = new();
var jsonFiles = Directory.EnumerateFiles(inputDir, "*.json", SearchOption.AllDirectories);

foreach(var file in jsonFiles)
{
var clearPath = file.Replace(inputDir, "");

var parts = clearPath.TrimStart(Path.DirectorySeparatorChar).Split(Path.DirectorySeparatorChar);

if(parts.Length != 3)
continue;

string groupID = parts[0].Trim('[', ']');
string type = parts[1];

string subGroupID = Path.GetFileNameWithoutExtension(parts[2] );

using var subStream = FileManager.OpenRead(file);
var subGroupData = JsonSerializer.DeserializeObject<MSubGroupData>(subStream, MSubGroupData.Context);

if(!resInfo.Groups.TryGetValue(groupID, out var groupMap) )
{
groupMap = new(true);

resInfo.Groups[groupID] = groupMap;
}

groupMap.SubGroup[subGroupID] = subGroupData;
}

foreach(var grp in resInfo.Groups.Values)
grp.IsComposite = grp.SubGroup.Count > 1;

return resInfo;
}

public static readonly JsonSerializerContext Context = new OldResContext(JsonSerializer.Options);
}

// Context for serialization

[JsonSerializable(typeof(MSubGroupData) ) ]
[JsonSerializable(typeof(Dictionary<string, MSubGroupData>) ) ]

[JsonSerializable(typeof(GroupMap) ) ]
[JsonSerializable(typeof(Dictionary<string, GroupMap>) ) ]

[JsonSerializable(typeof(ResInfo) ) ]

public partial class OldResContext : JsonSerializerContext
{
}

}