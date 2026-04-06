using NitroRectangles.Core;
using NitroRectangles.Core.Models;

namespace NitroRectangles.Tests;

public class RectangleProcessorTests
{
    private RectangleProcessor _sut;

    [SetUp]
    public void Setup()
    {
        _sut = new RectangleProcessor();
    }

    [Test]
    public void GetIntersections_WithNoRectangles_ShouldReturnEmptyList()
    {
        var rectangles = new List<Rectangle>();

        var intersections = _sut.GetIntersections(rectangles);

        Assert.That(intersections, Is.Empty);
    }

    [Test]
    public void GetIntersections_WithNonOverlappingRectangles_ShouldReturnEmptyList()
    {
        var rectangles = new List<Rectangle>
        {
            new Rectangle { Id = 1, X = 0, Y = 0, Width = 10, Height = 10 },
            new Rectangle { Id = 2, X = 20, Y = 20, Width = 10, Height = 10 }
        };

        var intersections = _sut.GetIntersections(rectangles);

        Assert.That(intersections, Is.Empty);
    }

    [Test]
    public void GetIntersections_WithOverlappingRectangles_ShouldReturnIntersections()
    {
        var rectangles = new List<Rectangle>
        {
            new Rectangle { Id = 1, X = 0, Y = 0, Width = 10, Height = 10 },
            new Rectangle { Id = 2, X = 5, Y = 5, Width = 10, Height = 10 }
        };

        var intersections = _sut.GetIntersections(rectangles);

        Assert.That(intersections, Is.Not.Empty);
        Assert.That(intersections.Count, Is.EqualTo(1));
        Assert.That(intersections[0].RectangleIds.Contains(1), Is.True);
        Assert.That(intersections[0].RectangleIds.Contains(2), Is.True);
        Assert.That(intersections[0].X, Is.EqualTo(5));
        Assert.That(intersections[0].Y, Is.EqualTo(5));
        Assert.That(intersections[0].Width, Is.EqualTo(5));
        Assert.That(intersections[0].Height, Is.EqualTo(5));
    }

    [Test]
    public void GetIntersections_WithTwoSeparateIntersections_ShouldReturnBoth()
    {
        var rectangles = new List<Rectangle>
        {
            new Rectangle { Id = 1, X = 0, Y = 0, Width = 10, Height = 10 },
            new Rectangle { Id = 2, X = 5, Y = 5, Width = 10, Height = 10 },
            new Rectangle { Id = 3, X = 15, Y = 15, Width = 10, Height = 10 },
            new Rectangle { Id = 4, X = 20, Y = 20, Width = 10, Height = 10 }
        };

        var intersections = _sut.GetIntersections(rectangles);

        Assert.That(intersections, Is.Not.Empty);
        Assert.That(intersections.Count, Is.EqualTo(2));
        Assert.That(intersections[0].RectangleIds.Contains(1), Is.True);
        Assert.That(intersections[0].RectangleIds.Contains(2), Is.True);
        Assert.That(intersections[1].RectangleIds.Contains(3), Is.True);
        Assert.That(intersections[1].RectangleIds.Contains(4), Is.True);
    }

    [Test]
    public void GetIntersections_WithThreeRectanglesIntersecting_ShouldReturnAll()
    {
        var rectangles = new List<Rectangle>
        {
            new Rectangle { Id = 1, X = 0, Y = 0, Width = 10, Height = 10 },
            new Rectangle { Id = 2, X = 5, Y = 5, Width = 5, Height = 5 },
            new Rectangle { Id = 3, X = 7, Y = 7, Width = 3, Height = 3 }
        };

        var intersections = _sut.GetIntersections(rectangles);

        Assert.That(intersections, Is.Not.Empty);
        Assert.That(intersections.Count, Is.EqualTo(4));

        // Check all intersection combinations
        Assert.That(intersections[0].RectangleIds.SetEquals(new HashSet<int> { 1, 2 }), Is.True);
        Assert.That(intersections[1].RectangleIds.SetEquals(new HashSet<int> { 1, 3 }), Is.True);
        Assert.That(intersections[2].RectangleIds.SetEquals(new HashSet<int> { 2, 3 }), Is.True);
        Assert.That(intersections[3].RectangleIds.SetEquals(new HashSet<int> { 1, 2, 3 }), Is.True);

        // Check intersection areas
        Assert.That(intersections[0].X, Is.EqualTo(5));
        Assert.That(intersections[0].Y, Is.EqualTo(5));
        Assert.That(intersections[0].Width, Is.EqualTo(5));
        Assert.That(intersections[0].Height, Is.EqualTo(5));

        Assert.That(intersections[1].X, Is.EqualTo(7));
        Assert.That(intersections[1].Y, Is.EqualTo(7));
        Assert.That(intersections[1].Width, Is.EqualTo(3));
        Assert.That(intersections[1].Height, Is.EqualTo(3));

        Assert.That(intersections[2].X, Is.EqualTo(7));
        Assert.That(intersections[2].Y, Is.EqualTo(7));
        Assert.That(intersections[2].Width, Is.EqualTo(3));
        Assert.That(intersections[2].Height, Is.EqualTo(3));

        Assert.That(intersections[3].X, Is.EqualTo(7));
        Assert.That(intersections[3].Y, Is.EqualTo(7));
        Assert.That(intersections[3].Width, Is.EqualTo(3));
        Assert.That(intersections[3].Height, Is.EqualTo(3));
    }
}
