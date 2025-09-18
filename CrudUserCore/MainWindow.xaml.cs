using Application.Services;
using CompositionRoot;
using Domain.Entities;
using Microsoft.Data.SqlClient;
using System.Printing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace CrudUserCore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public readonly UserService _userService;
        public MainWindow()
        {
            InitializeComponent();
            _userService = ServiceFactory.CreateUserService();
            LoadUsers();

        }
        private void LoadUsers()
        {
            dgUsers.ItemsSource = null;
            dgUsers.ItemsSource = _userService.GetUsers();
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtName.Text) &&
                    !string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    _userService.CreateUser(new User { Name = txtName.Text, Email = txtEmail.Text });
                    LoadUsers();
                    txtName.Clear();
                    txtEmail.Clear();
                }
                else
                {
                    MessageBox.Show("Debes ingresar nombre y email.");
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("El email ya existe. Por favor ingresa uno diferente.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                _userService.UpdateUser(new User{Id = selectedUser.Id,Name = txtName.Text, Email = txtEmail.Text});
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Selecciona un usuario de la lista.");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                _userService.DeleteUser(selectedUser.Id);
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Selecciona un usuario de la lista.");
            }
        }
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }
    }
}