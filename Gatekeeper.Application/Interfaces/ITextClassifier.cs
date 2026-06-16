using Gatekeeper.Application.Models;

namespace Gatekeeper.Application.Interfaces;

public interface ITextClassifier
{
    ModerationResult Analyze(string content);
}
//Contrato do que deve ser feito com o que é capturado.