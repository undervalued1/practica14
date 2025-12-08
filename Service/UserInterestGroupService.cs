using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Data;

namespace WPF_praktikaa7.Service
{
    public class UserInterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public ObservableCollection<UserInterestGroup> UserInterestGroups { get; set; } = new();

        public void GetAll()
        {
            var items = _db.UserInterestGroups
                .Include(uig => uig.User)
                .Include(uig => uig.InterestGroup)
                .AsNoTracking() // Используем AsNoTracking
                .ToList();

            UserInterestGroups.Clear();
            foreach (var item in items)
            {
                UserInterestGroups.Add(item);
            }
        }

        public UserInterestGroupService()
        {
            GetAll();
        }

        public void Add(UserInterestGroup userInterestGroup)
        {
            _db.UserInterestGroups.Add(userInterestGroup);
            _db.SaveChanges();
            GetAll(); // Перезагружаем все данные
        }

        public void Remove(UserInterestGroup userInterestGroup)
        {
            // Находим запись в БД
            var itemToRemove = _db.UserInterestGroups
                .FirstOrDefault(uig => uig.UserId == userInterestGroup.UserId &&
                                       uig.InterestGroupId == userInterestGroup.InterestGroupId);

            if (itemToRemove != null)
            {
                _db.UserInterestGroups.Remove(itemToRemove);
                _db.SaveChanges();
                GetAll(); // Перезагружаем все данные
            }
        }

        public ObservableCollection<UserInterestGroup> GetByGroupId(int groupId)
        {
            var items = _db.UserInterestGroups
                .Include(uig => uig.User)
                .ThenInclude(u => u.UserProfile)
                .Where(uig => uig.InterestGroupId == groupId)
                .AsNoTracking() // Используем AsNoTracking
                .ToList();

            return new ObservableCollection<UserInterestGroup>(items);
        }

        public ObservableCollection<UserInterestGroup> GetByUserId(int userId)
        {
            var items = _db.UserInterestGroups
                .Include(uig => uig.InterestGroup)
                .Where(uig => uig.UserId == userId)
                .AsNoTracking() // Используем AsNoTracking
                .ToList();

            return new ObservableCollection<UserInterestGroup>(items);
        }

        public bool UserInGroup(int userId, int groupId)
        {
            return _db.UserInterestGroups.Any(uig => uig.UserId == userId && uig.InterestGroupId == groupId);
        }
    }
}