using NitroRectangles.Core;
using NitroRectangles.Core.Models;
using System.Text;

if (args.Length == 0)
{
    Console.WriteLine("Usage: NitroRectangles <json-file-path>");
    Console.WriteLine("Example: NitroRectangles rectangles.json");
    return 1;
}

var filePath = args[0];

if (!File.Exists(filePath))
{
    Console.WriteLine($"Error: File '{filePath}' not found.");
    return 1;
}

try
{
    var rectangles = JsonLoader.LoadRectangles(filePath);
    var processor = new RectangleProcessor();
    var intersections = processor.GetIntersections(rectangles);
    
    var output = FormatOutput(rectangles, intersections);
    Console.WriteLine(output);
    
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"Error processing file: {ex.Message}");
    return 1;
}

static string FormatOutput(List<Rectangle> rectangles, List<Intersection> intersections)
{
    var sb = new StringBuilder();
    
    sb.AppendLine("Input:");
    var validRectangles = rectangles.Where(r => r.IsValid()).Take(10).ToList();
    
    if (validRectangles.Count == 0)
    {
        // Empty input case
    }
    else
    {
        foreach (var rect in validRectangles)
        {
            sb.AppendLine($"\t{rect.Id}: Rectangle at ({rect.X},{rect.Y}), w={rect.Width}, h={rect.Height}.");
        }
    }

    sb.AppendLine();
    sb.AppendLine("Intersections");
    
    if (intersections.Count > 0)
    {
        foreach (var intersection in intersections)
        {
            var rectIds = intersection.RectangleIds.OrderBy(id => id).ToList();
            string idsString;
            
            if (rectIds.Count == 1)
            {
                idsString = rectIds[0].ToString();
            }
            else if (rectIds.Count == 2)
            {
                idsString = $"{rectIds[0]} and {rectIds[1]}";
            }
            else
            {
                var allButLast = string.Join(", ", rectIds.Take(rectIds.Count - 1));
                idsString = $"{allButLast} and {rectIds.Last()}";
            }
            
            sb.AppendLine($"\tBetween rectangle {idsString} at ({intersection.X},{intersection.Y}), w={intersection.Width}, h={intersection.Height}.");
        }
    }

    return sb.ToString();
}
