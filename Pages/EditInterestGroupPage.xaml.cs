using System.Windows;
using System.Windows.Controls;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    public partial class EditInterestGroupPage : Page
    {
        private readonly InterestGroupService _service;
        private readonly InterestGroup _originalGroup;

        public EditInterestGroupPage(InterestGroupService service, InterestGroup group = null)
        {
            InitializeComponent();
            _service = service;

            if (group == null)
            {
                // Новая группа
                _originalGroup = new InterestGroup();
                TitleTextBlock.Text = "Создание группы интересов";
            }
            else
            {
                // Редактирование существующей группы
                _originalGroup = group;
                TitleTextBox.Text = group.Title ?? "";
                DescriptionTextBox.Text = group.Description ?? "";
                TitleTextBlock.Text = "Редактирование группы интересов";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Получаем значения из TextBox
            string title = TitleTextBox.Text;
            string description = DescriptionTextBox.Text;

            // Проверяем, что Title не пустой
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите название группы!");
                return;
            }

            // Проверка уникальности названия
            if (!_service.IsTitleUnique(title, _originalGroup.Id))
            {
                MessageBox.Show("Группа с таким названием уже существует!");
                return;
            }

            // Обновляем свойства оригинальной группы
            _originalGroup.Title = title.Trim();
            _originalGroup.Description = description?.Trim() ?? "";

            try
            {
                if (_originalGroup.Id == 0)
                {
                    // Новая группа
                    _service.Add(_originalGroup);
                    MessageBox.Show("Группа создана!");
                }
                else
                {
                    // Существующая группа
                    _service.Update(_originalGroup);
                    MessageBox.Show("Группа обновлена!");
                }

                NavigationService.GoBack();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}