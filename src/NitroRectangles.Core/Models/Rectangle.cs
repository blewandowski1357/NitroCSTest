namespace NitroRectangles.Core.Models;

public class Rectangle
{
    public int Id { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public bool IsValid() => Width > 0 && Height > 0;
}