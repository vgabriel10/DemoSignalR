using Microsoft.AspNetCore.SignalR;
using SignalR.API.Models;

namespace SignalR.API.Hubs
{
    public class DataGridHub : Hub
    {
        private static List<Usuario> usuarios = new List<Usuario>();


        public async Task AdicionarUsuario(Usuario usuario)
        {
            usuarios.Add(usuario);
            await Clients.All.SendAsync("ReceberUsuario", usuario);
        }

        public async Task ListarUsuarios()
        {
            await Clients.Caller.SendAsync("ReceberUsuario", usuarios);
        }
    }  
}
