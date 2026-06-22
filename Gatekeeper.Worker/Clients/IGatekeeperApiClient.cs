namespace Gatekeeper.Worker.Clients;

public interface IGatekeeperApiClient
{
    Task SendCommentAsync(string commentContent);
}