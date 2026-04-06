namespace NitroRectangles.Core;

using System.Collections.Generic;
using NitroRectangles.Core.Models;

public class RectangleProcessor
{
    public List<Intersection> GetIntersections(List<Rectangle> rectangles)
    {
        var output = new List<Intersection>();

        // As per assignment instructions:
        // Your program must be able
        // to process JSON files containing at least 10 rectangles. You may discard the remaining
        // rectangles after the first 10.
        var input = rectangles
            .Where(r => r.IsValid())
            .Take(10)
            .ToList();

        var investigatedIntersections = new Dictionary<string, Intersection>();

        foreach (var rectangle in input)
        {
            // Create intersection from the rectangle itself.
            var baseIntersection = new Intersection
            {
                RectangleIds = new HashSet<int> { rectangle.Id },
                X = rectangle.X,
                Y = rectangle.Y,
                Width = rectangle.Width,
                Height = rectangle.Height
            };

            // Mark rectangle as investigated and add it to output for future intersection checks.
            MarkInvestigated(baseIntersection, investigatedIntersections, output);

            var existingIntersections = output.ToList();

            // Check if the intersection intersects with any previous intersections.
            // This will ensure we consider all intersections with one or more participating rectangles.
            foreach (var existing in existingIntersections)
            {
                if (existing.RectangleIds.Contains(rectangle.Id))
                {
                    continue;
                }

                // The intersection check itself
                var newIntersection = CheckIntersection(existing, rectangle);
                if (newIntersection != null)
                {
                    MarkInvestigated(newIntersection, investigatedIntersections, output);
                }
            }
        }

        return output
            .Where(i => i.RectangleIds.Count > 1)
            .OrderBy(i => i.RectangleIds.Count)
            .ThenBy(i => string.Join(",", i.RectangleIds.OrderBy(id => id)))
            .ToList();
    }

    private Intersection? CheckIntersection(Intersection a, Rectangle b)
    {
        // Assuming X,Y is top left corner, and H and W are positive
        // We find intersection's top left corner by taking max of X and Y of investigated rectangles
        // We find bottom left corner by taking min of X + W and Y + H
        // If the resulting width or height is negative, there is no intersection.
        var x1 = Math.Max(a.X, b.X);
        var y1 = Math.Max(a.Y, b.Y);
        var x2 = Math.Min(a.X + a.Width, b.X + b.Width);
        var y2 = Math.Min(a.Y + a.Height, b.Y + b.Height);

        int width = x2 - x1;
        int height = y2 - y1;

        if (width <= 0 || height <= 0)
        {
            return null;
        }

        return new Intersection
        {
            RectangleIds = new HashSet<int>(a.RectangleIds) { b.Id },
            X = x1,
            Y = y1,
            Width = width,
            Height = height
        };
    }

    private void MarkInvestigated(Intersection intersection,
        Dictionary<string, Intersection> investigatedIntersections,
        List<Intersection> output)
    {
        var key = GetIntersectionKey(intersection.RectangleIds);
        if (!investigatedIntersections.ContainsKey(key))
        {
            investigatedIntersections[key] = intersection;
            output.Add(intersection);
        }
    }

    private string GetIntersectionKey(HashSet<int> rectangleIds)
    {
        return string.Join(",", rectangleIds.OrderBy(id => id));
    }
}