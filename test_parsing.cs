using System;
using System.Text.Json;

public class ValidationResult
{
    public bool IsValid { get; set; }
    public string Reason { get; set; }
}

public static class AiParsingUtils
{
    public static string ExtractJson(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var clean = input.Trim();
        int jsonBlockStart = clean.IndexOf("```json", StringComparison.OrdinalIgnoreCase);
        if (jsonBlockStart != -1)
        {
            int contentStart = jsonBlockStart + 7;
            int jsonBlockEnd = clean.IndexOf("```", contentStart);
            if (jsonBlockEnd != -1)
            {
                return clean.Substring(contentStart, jsonBlockEnd - contentStart).Trim();
            }
        }
        int blockStart = clean.IndexOf("```");
        if (blockStart != -1)
        {
            int contentStart = blockStart + 3;
            int blockEnd = clean.IndexOf("```", contentStart);
            if (blockEnd != -1)
            {
                var content = clean.Substring(contentStart, blockEnd - contentStart).Trim();
                if (content.StartsWith("json", StringComparison.OrdinalIgnoreCase))
                {
                    content = content.Substring(4).Trim();
                }
                return content;
            }
        }
        int firstBrace = clean.IndexOf('{');
        int lastBrace = clean.LastIndexOf('}');
        if (firstBrace != -1 && lastBrace != -1 && lastBrace > firstBrace)
        {
            return clean.Substring(firstBrace, lastBrace - firstBrace + 1).Trim();
        }
        return clean;
    }
}

public class Program
{
    public static void Main()
    {
        string chattyResponse = @"**Analysis of the branch name main**

1. **Common Git branch-naming conventions**
   - Use only lowercase letters, numbers, hyphens (-) or underscores (_).
   - Avoid spaces and special characters.

3. **Conclusion**
   The branch name main adheres to the typical formatting rules.

---

**Validation Result**

```json
{
  ""isValid"": true,
  ""reason"": ""The branch name 'main' is a widely accepted and standard name.""
}
```";

        Console.WriteLine("Testing ExtractJson with chatty response...");
        string extracted = AiParsingUtils.ExtractJson(chattyResponse);
        Console.WriteLine("Extracted JSON:");
        Console.WriteLine(extracted);

        try
        {
            var result = JsonSerializer.Deserialize<ValidationResult>(extracted, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            Console.WriteLine($"Parse Success! IsValid: {result.IsValid}, Reason: {result.Reason}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Parse Failed: {ex.Message}");
        }
    }
}
