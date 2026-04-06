using Newtonsoft.Json;

namespace NitroRectangles.Core.InputData;

public class Rect
{
    [JsonProperty("x")]
    public int X { get; set; }

    [JsonProperty("y")]
    public int Y { get; set; }

    [JsonProperty("w")]
    public int W { get; set; }

    [JsonProperty("h")]
    public int H { get; set; }
}

public class Root
{
    [JsonProperty("rects")]
    public required List<Rect> Rects { get; set; }
}