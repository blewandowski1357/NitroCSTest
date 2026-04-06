using NitroRectangles.Core;
using NitroRectangles.Core.Models;
using System.Text;

namespace NitroRectangles.Tests;

/// <summary>
/// Integration tests that validate complete end-to-end processing of JSON files
/// with known expected outputs, covering simple cases, complex intersections, and edge cases.
/// </summary>
public class IntegrationTests
{
    private RectangleProcessor _processor;

    [SetUp]
    public void Setup()
    {
        _processor = new RectangleProcessor();
    }

    #region Simple Test Cases

    [Test]
    public void SimpleTwoRectangles_ShouldProduceExpectedOutput()
    {
        var testFile = "test_data/simple_two_rectangles.json";
        var expectedFile = "test_data/simple_two_rectangles.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void SimpleThreeRectangles_ShouldProduceExpectedOutput()
    {
        var testFile = "test_data/simple_three_rectangles.json";
        var expectedFile = "test_data/simple_three_rectangles.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void SpecExample_ShouldProduceExpectedOutput()
    {
        var testFile = "test_data/spec_example.json";
        var expectedFile = "test_data/spec_example.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    #endregion

    #region Complex Intersection Test Cases

    [Test]
    public void ConcentricRectangles_ShouldHandleMultipleOverlappingLevels()
    {
        var testFile = "test_data/concentric_rectangles.json";
        var expectedFile = "test_data/concentric_rectangles.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void ComplexGrid_ShouldHandleGridPattern()
    {
        var testFile = "test_data/complex_grid.json";
        var expectedFile = "test_data/complex_grid.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    #endregion

    #region Edge Case Test Cases

    [Test]
    public void TouchingRectangles_ShouldNotIntersect()
    {
        var testFile = "test_data/edge_touching_no_overlap.json";
        var expectedFile = "test_data/edge_touching_no_overlap.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void OnePixelOverlap_ShouldDetectIntersection()
    {
        var testFile = "test_data/edge_one_pixel_overlap.json";
        var expectedFile = "test_data/edge_one_pixel_overlap.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void DuplicateRectangles_ShouldTreatAsDistinct()
    {
        var testFile = "test_data/edge_duplicate_rectangles.json";
        var expectedFile = "test_data/edge_duplicate_rectangles.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void MixedValidInvalid_ShouldFilterInvalidRectangles()
    {
        var testFile = "test_data/edge_mixed_invalid.json";
        var expectedFile = "test_data/edge_mixed_invalid.expected.txt";

        // This test uses LoadRectanglesWithoutValidation to avoid exception
        var rectangles = LoadRectanglesWithoutValidation(testFile);
        var intersections = _processor.GetIntersections(rectangles);
        var output = FormatOutput(rectangles.Where(r => r.IsValid()).Take(10).ToList(), intersections);
        var expected = File.ReadAllText(expectedFile).Trim();

        Assert.That(output.Trim(), Is.EqualTo(expected));
    }

    [Test]
    public void MoreThan10Rectangles_ShouldProcessOnlyFirst10()
    {
        var testFile = "test_data/edge_more_than_10.json";
        var expectedFile = "test_data/edge_more_than_10.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    [Test]
    public void EmptyFile_ShouldHandleGracefully()
    {
        var testFile = "test_data/edge_empty.json";
        var expectedFile = "test_data/edge_empty.expected.txt";

        ValidateTestCase(testFile, expectedFile);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Validates a test case by loading JSON, processing rectangles, and comparing to expected output.
    /// </summary>
    private void ValidateTestCase(string testFile, string expectedFile)
    {
        var rectangles = JsonLoader.LoadRectangles(testFile);
        var intersections = _processor.GetIntersections(rectangles);
        var output = FormatOutput(rectangles, intersections);
        var expected = File.ReadAllText(expectedFile).Trim();

        Assert.That(output.Trim(), Is.EqualTo(expected), 
            $"Output does not match expected for {testFile}");
    }

    /// <summary>
    /// Loads rectangles without validation for testing mixed valid/invalid scenarios.
    /// </summary>
    private List<Rectangle> LoadRectanglesWithoutValidation(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var root = Newtonsoft.Json.JsonConvert.DeserializeObject<Core.InputData.Root>(json)
            ?? throw new InvalidOperationException("Failed to deserialize JSON");

        return root.Rects.Select((r, index) => new Rectangle
        {
            Id = index + 1,
            X = r.X,
            Y = r.Y,
            Width = r.W,
            Height = r.H
        }).ToList();
    }

    /// <summary>
    /// Formats the output to match the expected format from the specification.
    /// </summary>
    private string FormatOutput(List<Rectangle> rectangles, List<Intersection> intersections)
    {
        var sb = new StringBuilder();
        
        // Input section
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

        // Intersections section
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

    #endregion

    #region Comprehensive Validation Tests

    /// <summary>
    /// Validates that the concentric rectangles test properly tests 2-6 way intersections.
    /// </summary>
    [Test]
    public void ConcentricRectangles_ShouldIncludeAllIntersectionLevels()
    {
        var testFile = "test_data/concentric_rectangles.json";
        var rectangles = JsonLoader.LoadRectangles(testFile);
        var intersections = _processor.GetIntersections(rectangles);

        // Should have 2-way through 6-way intersections
        var twoWay = intersections.Count(i => i.RectangleIds.Count == 2);
        var threeWay = intersections.Count(i => i.RectangleIds.Count == 3);
        var fourWay = intersections.Count(i => i.RectangleIds.Count == 4);
        var fiveWay = intersections.Count(i => i.RectangleIds.Count == 5);
        var sixWay = intersections.Count(i => i.RectangleIds.Count == 6);

        Assert.That(twoWay, Is.EqualTo(15), "Should have 15 two-way intersections (6 choose 2)");
        Assert.That(threeWay, Is.EqualTo(20), "Should have 20 three-way intersections (6 choose 3)");
        Assert.That(fourWay, Is.EqualTo(15), "Should have 15 four-way intersections (6 choose 4)");
        Assert.That(fiveWay, Is.EqualTo(6), "Should have 6 five-way intersections (6 choose 5)");
        Assert.That(sixWay, Is.EqualTo(1), "Should have 1 six-way intersection (all rectangles)");
    }

    /// <summary>
    /// Validates that duplicate rectangles are treated as distinct.
    /// </summary>
    [Test]
    public void DuplicateRectangles_ShouldCreateDistinctIntersections()
    {
        var testFile = "test_data/edge_duplicate_rectangles.json";
        var rectangles = JsonLoader.LoadRectangles(testFile);
        var intersections = _processor.GetIntersections(rectangles);

        // Rectangles 1 and 2 are identical, both should intersect with 3
        Assert.That(intersections.Count, Is.EqualTo(4), "Should have 4 intersections: 1-2, 1-3, 2-3, and 1-2-3");
        
        var intersection1_2 = intersections.FirstOrDefault(i => i.RectangleIds.SetEquals(new HashSet<int> { 1, 2 }));
        Assert.That(intersection1_2, Is.Not.Null, "Should have intersection between duplicate rectangles 1 and 2");
    }

    /// <summary>
    /// Validates that only first 10 rectangles are processed.
    /// </summary>
    [Test]
    public void MoreThan10Rectangles_ShouldIgnoreRectanglesAfter10()
    {
        var testFile = "test_data/edge_more_than_10.json";
        var rectangles = JsonLoader.LoadRectangles(testFile);
        var intersections = _processor.GetIntersections(rectangles);

        // Should have exactly 9 intersections (10 rectangles in a chain, adjacent pairs overlap)
        Assert.That(intersections.Count, Is.EqualTo(9), "Should only have 9 intersections from first 10 rectangles");
        
        // Verify no intersection involves rectangle 11 or 12
        foreach (var intersection in intersections)
        {
            Assert.That(intersection.RectangleIds.Max(), Is.LessThanOrEqualTo(10), 
                "No intersection should involve rectangles beyond ID 10");
        }
    }

    #endregion
}
