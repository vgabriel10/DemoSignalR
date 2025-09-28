using Microsoft.AspNetCore.SignalR.Client;
using System.Windows;

namespace SignalR.Client
{
    public partial class MainWindow : Window
    {
        private HubConnection _connection;

        public MainWindow()
        {
            InitializeComponent();
            IniciarConexao();
        }

        private async void IniciarConexao()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7283/chatHub")
                .WithAutomaticReconnect()
                .Build();

            _connection.On<string, string>("ReceberMensagem", (usuario, mensagem) =>
            {
                Dispatcher.Invoke(() =>
                {
                    txtMensagens.AppendText($"{usuario}: {mensagem}{Environment.NewLine}");
                    txtMensagens.ScrollToEnd();
                });
            });

            try
            {
                await _connection.StartAsync();
                txtMensagens.AppendText("Conectado ao servidor...\n");
            }
            catch (System.Exception ex)
            {
                txtMensagens.AppendText($"Erro ao conectar: {ex.Message}\n");
            }
        }

        private async void btnEnviar_Click(object sender, RoutedEventArgs e)
        {
            if (_connection.State == HubConnectionState.Connected)
            {
                var mensagem = txtMensagem.Text.Trim();
                if (!string.IsNullOrEmpty(mensagem))
                {
                    try
                    {
                        await _connection.InvokeAsync("EnviarMensagem", "ClienteWPF", mensagem);
                        txtMensagem.Clear();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Erro ao enviar mensagem: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Ainda não conectado ao servidor SignalR.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnNovaTela_Click(object sender, RoutedEventArgs e)
        {
            var novaTela = new MainWindow();
            double posX = this.Left + 200;
            if (posX + novaTela.Width > SystemParameters.PrimaryScreenWidth)
                posX = 50;

            novaTela.Left = posX;
            novaTela.Show();
        }

        private void btnAbrirNovaPagina_Click(object sender, RoutedEventArgs e)
        {
            var telaGrupo = new Organizacao();
            telaGrupo.Show();
        }

        private void BtnDataGridSignalR(object sender, RoutedEventArgs e)
        {
            var dataGridSignalR = new DataGridTempoReal();
            dataGridSignalR.Show();
        }
    }
}
