using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_praktikaa7.Classes
{
    public class InterestGroup : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _title = ""; // Инициализируем пустой строкой
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _description = ""; // Инициализируем пустой строкой
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private ObservableCollection<UserInterestGroup> _userInterestGroups;
        public ObservableCollection<UserInterestGroup> UserInterestGroups
        {
            get => _userInterestGroups;
            set => SetProperty(ref _userInterestGroups, value);
        }

        public InterestGroup()
        {
            UserInterestGroups = new ObservableCollection<UserInterestGroup>();
        }
    }
}
