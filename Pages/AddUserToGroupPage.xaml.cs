using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    public partial class AddUserToGroupPage : Page
    {
        private readonly InterestGroup _group;
        private readonly UserService _userService;
        private readonly UserInterestGroupService _userGroupService;
        private readonly GroupMembersPage _parentPage; // Добавляем поле

        public AddUserToGroupPage(InterestGroup group, GroupMembersPage parentPage = null)
        {
            InitializeComponent();
            _group = group;
            _userService = new UserService();
            _userGroupService = new UserInterestGroupService();
            _parentPage = parentPage; // Сохраняем ссылку

            Loaded += AddUserToGroupPage_Loaded;
        }

        private void AddUserToGroupPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAvailableUsers();

            // Устанавливаем значения по умолчанию
            RoleComboBox.SelectedIndex = 0; // Участник
            JoinedDatePicker.SelectedDate = DateTime.Now;
        }

        private void LoadAvailableUsers()
        {
            // Очищаем ComboBox
            UsersComboBox.Items.Clear();

            // Получаем всех пользователей
            var allUsers = _userService.Users;

            // Получаем пользователей, которые уже в группе
            var groupMembers = _userGroupService.GetByGroupId(_group.Id);
            var memberIds = groupMembers.Select(m => m.UserId).ToList();

            // Добавляем пользователей, которые еще не в группе
            foreach (var user in allUsers.Where(u => !memberIds.Contains(u.Id)))
            {
                UsersComboBox.Items.Add(user);
            }

            // Устанавливаем DisplayMemberPath ПОСЛЕ добавления элементов
            UsersComboBox.DisplayMemberPath = "Name";
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (UsersComboBox.SelectedItem is not User selectedUser)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            if (!JoinedDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату вступления!");
                return;
            }

            var isModerator = RoleComboBox.SelectedIndex == 1; // 0 - участник, 1 - модератор

            var userInterestGroup = new UserInterestGroup
            {
                UserId = selectedUser.Id,
                InterestGroupId = _group.Id,
                JoinedAt = JoinedDatePicker.SelectedDate.Value,
                IsModerator = isModerator
            };

            _userGroupService.Add(userInterestGroup);

            // Обновляем список участников на родительской странице
            if (_parentPage != null)
            {
                _parentPage.RefreshMembers();
            }

            MessageBox.Show("Пользователь добавлен в группу!");
            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}