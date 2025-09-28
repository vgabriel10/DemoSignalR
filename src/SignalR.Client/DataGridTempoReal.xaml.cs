using Microsoft.AspNetCore.SignalR.Client;
using SignalR.Client.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace SignalR.Client
{
    public partial class DataGridTempoReal : Window
    {
        private HubConnection _connection;
        private ObservableCollection<Usuario> usuarios = new ObservableCollection<Usuario>();

        public DataGridTempoReal()
        {
            InitializeComponent();
            dgUsuarios.ItemsSource = usuarios;
            IniciarConexao();
        }

        private async void IniciarConexao()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7283/DataGridHub")
                .WithAutomaticReconnect()
                .Build();

            _connection.On<Usuario>("ReceberUsuario", usuario =>
            {
                Dispatcher.Invoke(() =>
                {
                    usuarios.Add(usuario);
                });
            });

            try
            {
                await _connection.StartAsync();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao conectar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            var nome = txtNome.Text.Trim();
            var email = txtEmail.Text.Trim();

            var novoUsuario = new Usuario { Nome = nome, Email = email };

            try
            {
                await _connection.InvokeAsync("AdicionarUsuario", novoUsuario);
                txtNome.Clear();
                txtEmail.Clear();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao salvar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNovaInstancia_Click(object sender, RoutedEventArgs e)
        {
            var novaTela = new DataGridTempoReal();
            novaTela.Show();
        }
    }
}