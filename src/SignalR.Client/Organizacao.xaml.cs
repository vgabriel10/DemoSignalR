using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Windows;

namespace SignalR.Client
{
    public partial class Organizacao : Window
    {
        private HubConnection _connection;
        private bool _estaNoGrupo = false;

        public Organizacao()
        {
            InitializeComponent();
            IniciarConexao();
        }

        private async void IniciarConexao()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7283/organizacaoHub")
                .WithAutomaticReconnect()
                .Build();

            _connection.On<string, string>("ReceberDados", (grupoId, valor) =>
            {
                Dispatcher.Invoke(() =>
                {
                    txtMensagens.AppendText($"{valor}{Environment.NewLine}");
                });
            });

            _connection.On<string>("Notificacao", (msg) =>
            {
                Dispatcher.Invoke(() =>
                {
                    txtMensagens.AppendText($"{msg}{Environment.NewLine}");
                });
            });

            try
            {
                await _connection.StartAsync();
                txtMensagens.AppendText("Conectado ao servidor...\n");
            }
            catch (Exception ex)
            {
                txtMensagens.AppendText($"Erro: {ex.Message}\n");
            }
        }

        private async void BtnEntrarSair_Click(object sender, RoutedEventArgs e)
        {
            var grupoId = txtGrupoId.Text;

            if (string.IsNullOrWhiteSpace(grupoId))
            {
                MessageBox.Show("Informe o ID do grupo.");
                return;
            }

            try
            {
                if (!_estaNoGrupo)
                {
                    await _connection.InvokeAsync("EntrarNoGrupo", grupoId);
                    txtGrupoId.IsEnabled = false;
                    btnEntrarSair.Content = "Sair do Grupo";
                    _estaNoGrupo = true;
                }
                else
                {
                    await _connection.InvokeAsync("SairDoGrupo", grupoId);
                    txtGrupoId.IsEnabled = true;
                    btnEntrarSair.Content = "Entrar no Grupo";
                    _estaNoGrupo = false;
                }
            }
            catch (Exception ex)
            {
                txtMensagens.AppendText($"Erro: {ex.Message}\n");
            }
        }

        private async void BtnEnviar_Click(object sender, RoutedEventArgs e)
        {
            var grupoId = txtGrupoId.Text;
            var valor = txtValor.Text;

            if (!_estaNoGrupo)
            {
                MessageBox.Show("Você precisa estar em um grupo para enviar valores.");
                return;
            }

            if (string.IsNullOrWhiteSpace(valor))
            {
                MessageBox.Show("Informe um valor para enviar.");
                return;
            }

            try
            {
                await _connection.InvokeAsync("EnviarDados", grupoId, valor);
            }
            catch (Exception ex)
            {
                txtMensagens.AppendText($"Erro ao enviar: {ex.Message}\n");
            }
        }

        private void BtnNovaTela_Click(object sender, RoutedEventArgs e)
        {
            var novaTela = new Organizacao();
            novaTela.Show();
        }

        private void BtnLimpar_Click(object sender, RoutedEventArgs e)
        {
            txtMensagens.Clear();
        }

    }
}
