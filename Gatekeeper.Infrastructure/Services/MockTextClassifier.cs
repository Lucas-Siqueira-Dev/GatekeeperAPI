using Gatekeeper.Application.Models;

namespace Gatekeeper.Infrastructure.Services;

using Application.Interfaces;

public class MockTextClassifier : ITextClassifier
{
    public ModerationResult Analyze(string content)
    {
        // Simula uma IA validando o texto.
        bool isOffensive = content.Contains("feio", StringComparison.OrdinalIgnoreCase);
        string reason = isOffensive ? "Linguagem imprópria detectada." : string.Empty;

        // Retorna o nosso objeto rico (99% de confiança, pois é uma regra fixa)
        return new ModerationResult(isOffensive, reason, 0.99);
    }
}