using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    /// <summary>
    /// Логика взаимодействия для RoleUsersPage.xaml
    /// </summary>
    public partial class RoleUsersPage : Page
    {
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public string RoleTitle { get; set; }
        public int UsersCount => Users.Count;

        private Role _role;

        public RoleUsersPage(Role role)
        {
            InitializeComponent();
            _role = role;
            RoleTitle = $"Пользователи роли: {role.Title}";
            LoadUsers();
            DataContext = this;
        }

        private void LoadUsers()
        {
            Users.Clear();

            // Загружаем пользователей этой роли
            var userService = new UserService();
            var roleUsers = userService.Users.Where(u => u.RoleId == _role.RoleId).ToList();

            foreach (var user in roleUsers)
            {
                Users.Add(user);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
