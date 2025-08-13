using System.Collections.Generic;

namespace MyGram.Models;

public class AnalysisResult
{
    public Dictionary<string, int> WordFrequency { get; set; } = new();
    public Dictionary<int, int> PostFrequencyByHour { get; set; } = new();
    public List<string> SuggestedTimes { get; set; } = new();
    public string SuggestedLocation { get; set; } = "Bali";
}
