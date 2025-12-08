using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    public partial class GroupMembersPage : Page
    {
        private readonly InterestGroup _group;
        private readonly UserInterestGroupService _service;
        private ObservableCollection<UserInterestGroup> _members;

        public GroupMembersPage(InterestGroup group)
        {
            InitializeComponent();
            _group = group;
            _service = new UserInterestGroupService();
            _members = new ObservableCollection<UserInterestGroup>();

            LoadGroupInfo();
            LoadMembers();
        }

        private void LoadGroupInfo()
        {
            GroupTitleText.Text = _group.Title;
            GroupDescriptionText.Text = string.IsNullOrEmpty(_group.Description)
                ? "Описание отсутствует"
                : _group.Description;
        }

        private void LoadMembers()
        {
            _members.Clear();
            var members = _service.GetByGroupId(_group.Id);

            // Сортируем: сначала модераторы, потом обычные участники
            foreach (var member in members.OrderByDescending(m => m.IsModerator).ThenBy(m => m.User?.Name))
            {
                _members.Add(member);
            }

            MembersListView.ItemsSource = _members;
        }

        // Публичный метод для обновления списка
        public void RefreshMembers()
        {
            LoadMembers();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            // Передаем this как родительскую страницу
            NavigationService.Navigate(new AddUserToGroupPage(_group, this));
        }

        private void RemoveMember_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = MembersListView.SelectedItem as UserInterestGroup;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите участника!");
                return;
            }

            if (MessageBox.Show("Удалить участника из группы?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _service.Remove(selectedItem);
                _members.Remove(selectedItem);
            }
        }
    }
}