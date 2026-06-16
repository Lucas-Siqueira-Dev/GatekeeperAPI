namespace Gatekeeper.Application.Models;

public record ModerationResult(
    bool IsOffensive,
    string Reason,
    double ConfidenceScore
);
//Objeto que carrega o resultado da análise, indicando se o texto é seguro ou não e o motivo.