namespace NosyAgent.Core.LLM;
public interface ILanguageModel
{
    Task<LanguageModelResponse> GetResponseAsync(
        LanguageModelRequest request,
        CancellationToken cancellationToken = default);
}