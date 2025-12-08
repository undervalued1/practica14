using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UserService service { get; set; } = new();
        public User? user { get; set; } = null;

        public MainPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void GoForm(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPage(service));
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }

            // Создаем полную копию пользователя для редактирования
            var userCopy = new User
            {
                Id = user.Id,
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt,
                RoleId = user.RoleId,
                Role = user.Role,
                UserProfile = user.UserProfile != null ? new UserProfile
                {
                    AvatarUrl = user.UserProfile.AvatarUrl,
                    Phone = user.UserProfile.Phone,
                    Birthday = user.UserProfile.Birthday,
                    Bio = user.UserProfile.Bio
                } : new UserProfile()
            };

            NavigationService.Navigate(new EditPage(service, userCopy));
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }

            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
            }
        }

        private void Role(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleList());
        }
        private void InterestGroups(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroupsPage());
        } 
    }

}