using System.Text.Json;
using DocuBot.Cli.Models;

namespace DocuBot.Cli.AI;

public static class AiParsingUtils
{
    public static ValidationResult ParseValidationResult(string? rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            return new ValidationResult { IsValid = false, Reason = "Empty response from AI" };

        try
        {
            var cleanJson = ExtractJson(rawInput);
            var validationResult = JsonSerializer.Deserialize<ValidationResult>(cleanJson, new JsonSerializerOptions 
            {
                PropertyNameCaseInsensitive = true 
            });

            return validationResult ?? new ValidationResult { IsValid = false, Reason = "Agent responded with null result format" };
        }
        catch
        {
            return new ValidationResult { IsValid = false, Reason = "Agent responded with non-JSON format: " + rawInput };
        }
    }

    public static string ExtractJson(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var clean = input.Trim();

        // 1. Try to find the markdown code block for JSON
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

        // 2. Try to find generic code block if json block wasn't found
        int blockStart = clean.IndexOf("```");
        if (blockStart != -1)
        {
            int contentStart = blockStart + 3;
            int blockEnd = clean.IndexOf("```", contentStart);
            if (blockEnd != -1)
            {
                var content = clean.Substring(contentStart, blockEnd - contentStart).Trim();
                // If it starts with "json", remove it
                if (content.StartsWith("json", StringComparison.OrdinalIgnoreCase))
                {
                    content = content.Substring(4).Trim();
                }
                return content;
            }
        }

        // 3. Fallback: find the first '{' and last '}'
        int firstBrace = clean.IndexOf('{');
        int lastBrace = clean.LastIndexOf('}');
        if (firstBrace != -1 && lastBrace != -1 && lastBrace > firstBrace)
        {
            return clean.Substring(firstBrace, lastBrace - firstBrace + 1).Trim();
        }

        return clean;
    }
}
