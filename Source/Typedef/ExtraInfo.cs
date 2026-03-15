namespace PopCapResManager
{
/// <summary> Represents additional Info for a Resource </summary>

public struct ExtraInfo
{
// Res ID

public string ID;

// Res Parent

public string Parent;

// ctor

public ExtraInfo(string id, string parent)
{
ID = id;
Parent = parent;
}

}

}