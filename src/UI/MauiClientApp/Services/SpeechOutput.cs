namespace MauiClientApp.Services;

/// <summary>Reads text aloud. Voice input is not available in this build.</summary>
public interface ISpeechOutput
{
    Task SpeakAsync(string text, CancellationToken cancellationToken = default);
}

public sealed class TextToSpeechOutput : ISpeechOutput
{
    public Task SpeakAsync(string text, CancellationToken cancellationToken = default) =>
        TextToSpeech.Default.SpeakAsync(text, cancelToken: cancellationToken);
}
