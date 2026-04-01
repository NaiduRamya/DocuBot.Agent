namespace DocuBot.AIService.Models;

public class GroqRequest
{
    public string model { get; set; } = string.Empty;
    public List<GroqMessage> messages { get; set; } = new();
}

public class GroqMessage
{
    public string role { get; set; } = string.Empty;
    public string content { get; set; } = string.Empty;
}

public class GroqResponse
{
    public List<GroqChoice> choices { get; set; } = new();
}

public class GroqChoice
{
    public GroqMessage message { get; set; } = new();
}
