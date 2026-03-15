using System.Text.Json.Serialization;

namespace PopCapResManager
{
/// <summary> Represents a 2D Dimension </summary>

public class Dimension
{
/// <summary> Width </summary>

[JsonPropertyName("width") ]

public uint Width{ get; set; }

/// <summary> Height </summary>

[JsonPropertyName("height") ]

public uint Height{ get; set; }

// ctor
	
public Dimension()
{
}

// ctor2
	
public Dimension(uint width, uint height)
{
Width = width;
Height = height;
}

}

}