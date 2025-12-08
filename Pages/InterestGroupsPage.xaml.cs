using System.Windows;
using System.Windows.Controls;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    public partial class InterestGroupsPage : Page
    {
        private readonly InterestGroupService _service = new();

        public InterestGroupsPage()
        {
            InitializeComponent();
            Loaded += InterestGroupsPage_Loaded;
        }

        private void InterestGroupsPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshGroups();
        }

        // Метод для обновления списка
        private void RefreshGroups()
        {
            _service.GetAll(); // Перезагружаем данные из БД
            GroupsListView.ItemsSource = null; // Очищаем
            GroupsListView.ItemsSource = _service.InterestGroups; // Устанавливаем заново
        }

        private InterestGroup GetSelectedGroup()
        {
            return GroupsListView.SelectedItem as InterestGroup;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddGroup_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditInterestGroupPage(_service));
        }

        private void EditGroup_Click(object sender, RoutedEventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }

            NavigationService.Navigate(new EditInterestGroupPage(_service, group));
        }

        private void RemoveGroup_Click(object sender, RoutedEventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }

            if (MessageBox.Show("Удалить группу?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _service.Remove(group);
                RefreshGroups(); // Обновляем список после удаления
            }
        }

        private void ViewMembers_Click(object sender, RoutedEventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }

            NavigationService.Navigate(new GroupMembersPage(group));
        }
    }
}