using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    public partial class EditPage : Page
    {
        private UserService _service;
        public User _user = new();
        private User _originalUser; // Для хранения оригинала при редактировании
        bool isEdit = false;

        public EditPage(UserService service, User? editUser = null)
        {
            InitializeComponent();
            _service = service;

            if (editUser != null)
            {
                _user = editUser;
                _originalUser = _service.Users.FirstOrDefault(u => u.Id == editUser.Id);
                isEdit = true;

                // Инициализируем UserProfile если null
                if (_user.UserProfile == null)
                {
                    _user.UserProfile = new UserProfile();
                }
            }
            else
            {
                // Для нового пользователя создаем UserProfile
                _user.UserProfile = new UserProfile();
                // Устанавливаем текущую дату по умолчанию
                _user.CreatedAt = DateTime.Now;
            }

            DataContext = _user;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем валидацию
                if (!IsFormValid())
                {
                    MessageBox.Show("Пожалуйста, заполните все обязательные поля корректно",
                        "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Убеждаемся что UserProfile существует
                if (_user.UserProfile == null)
                {
                    _user.UserProfile = new UserProfile();
                }

                if (isEdit && _originalUser != null)
                {
                    // Обновляем свойства
                    _originalUser.Login = _user.Login;
                    _originalUser.Name = _user.Name;
                    _originalUser.Email = _user.Email;
                    _originalUser.Password = _user.Password;
                    _originalUser.CreatedAt = _user.CreatedAt;
                    _originalUser.RoleId = _user.RoleId;

                    // Обновляем UserProfile
                    if (_originalUser.UserProfile == null)
                    {
                        _originalUser.UserProfile = new UserProfile();
                        _originalUser.UserProfile.UserId = _originalUser.Id;
                    }

                    _originalUser.UserProfile.AvatarUrl = _user.UserProfile.AvatarUrl;
                    _originalUser.UserProfile.Phone = _user.UserProfile.Phone;
                    _originalUser.UserProfile.Birthday = _user.UserProfile.Birthday;
                    _originalUser.UserProfile.Bio = _user.UserProfile.Bio;

                    _service.Commit();
                    MessageBox.Show("Данные пользователя успешно обновлены!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Устанавливаем связь UserProfile с User
                    if (_user.UserProfile != null)
                    {
                        _user.UserProfile.User = _user;
                        _user.UserProfile.UserId = _user.Id;
                    }

                    _service.Add(_user);
                    MessageBox.Show("Пользователь успешно добавлен!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService.GoBack();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private bool IsFormValid()
        {
            // Базовая проверка обязательных полей
            if (string.IsNullOrWhiteSpace(_user.Login) ||
                string.IsNullOrWhiteSpace(_user.Name) ||
                string.IsNullOrWhiteSpace(_user.Email) ||
                string.IsNullOrWhiteSpace(_user.Password) ||
                _user.CreatedAt == default(DateTime))
            {
                return false;
            }

            return true;
        }
    }
}