namespace NitroRectangles.Core.Models;

using System.Collections.Generic;

public class Intersection
{
    public HashSet<int> RectangleIds { get; set; } = new HashSet<int>();
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}