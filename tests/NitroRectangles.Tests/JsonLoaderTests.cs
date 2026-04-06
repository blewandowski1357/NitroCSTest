using NitroRectangles.Core;
using NitroRectangles.Core.InputData;

namespace NitroRectangles.Tests;

public class JsonLoaderTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void LoadRectangles_WithValidJson_ShouldReturnRectangles()
    {
        var filePath = "test_data/valid_rectangles.json";
        var rectangles = JsonLoader.LoadRectangles(filePath);

        Assert.That(rectangles, Is.Not.Null);
        Assert.That(rectangles.Count, Is.EqualTo(2));
        Assert.That(rectangles[0].X, Is.EqualTo(10));
        Assert.That(rectangles[0].Y, Is.EqualTo(20));
        Assert.That(rectangles[0].Width, Is.EqualTo(30));
        Assert.That(rectangles[0].Height, Is.EqualTo(40));
    }

    [Test]
    public void LoadRectangles_WithInvalidJson_ShouldThrowException()
    {
        var filePath = "test_data/invalid_rectangles.json";

        Assert.Throws<InvalidOperationException>(() => JsonLoader.LoadRectangles(filePath));
    }
}