using Microsoft.AspNetCore.SignalR;

namespace SignalR.API.Hubs
{
    public class OrganizacaoHub : Hub
    {
        public async Task EntrarNoGrupo(string grupoId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, grupoId);
            await Clients.Caller.SendAsync("Notificacao", $"Você entrou no grupo {grupoId}");
        }

        public async Task SairDoGrupo(string grupoId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, grupoId);
            await Clients.Caller.SendAsync("Notificacao", $"Você saiu do grupo {grupoId}");
        }

        public async Task EnviarDados(string grupoId, string valor)
        {
            await Clients.Group(grupoId).SendAsync("ReceberDados", grupoId, valor);
        }
    }
}
