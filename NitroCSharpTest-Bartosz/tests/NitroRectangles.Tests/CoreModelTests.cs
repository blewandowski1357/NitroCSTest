using NitroRectangles.Core.Models;

namespace NitroRectangles.Tests;

public class CoreModelTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void CreateRectangle_WithValidDimensions_ShouldBeValid()
    {
        var rectangle = new Rectangle
        {
            X = 0,
            Y = 0,
            Width = 10,
            Height = 5
        };

        Assert.That(rectangle.IsValid(), Is.True);
    }

    [Test]
    public void CreateRectangle_WithZeroWidth_ShouldBeInvalid()
    {
        var rectangle = new Rectangle
        {
            X = 0,
            Y = 0,
            Width = 0,
            Height = 5
        };

        Assert.That(rectangle.IsValid(), Is.False);
    }

    [Test]
    public void CreateRectangle_WithNegativeHeight_ShouldBeInvalid()
    {
        var rectangle = new Rectangle
        {
            X = 0,
            Y = 0,
            Width = 10,
            Height = -5
        };

        Assert.That(rectangle.IsValid(), Is.False);
    }
}
