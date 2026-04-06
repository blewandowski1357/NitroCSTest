using Newtonsoft.Json;

namespace NitroRectangles.Core;

public class JsonLoader
{
    private static InputData.Root LoadFromFile(string filePath)
    {
        var json = File.ReadAllText(filePath);

        return JsonConvert.DeserializeObject<InputData.Root>(json)
            ?? throw new InvalidOperationException("Failed to deserialize JSON");
    }

    public static List<Models.Rectangle> LoadRectangles(string filePath)
    {
        var root = LoadFromFile(filePath);

        var rectangles = root.Rects.Select((r, index) => new Models.Rectangle
        {
            Id = index + 1,
            X = r.X,
            Y = r.Y,
            Width = r.W,
            Height = r.H
        }).ToList();

        if (rectangles.Any(r => !r.IsValid()))
        {
            throw new InvalidOperationException("One or more rectangles have invalid dimensions");
        }

        return rectangles;
    }
}
