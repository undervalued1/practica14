using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Data;

namespace WPF_praktikaa7.Service
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();

        public void GetAll()
        {
            var groups = _db.InterestGroups.AsNoTracking().ToList();
            InterestGroups.Clear();
            foreach (var group in groups)
            {
                InterestGroups.Add(group);
            }
        }

        public InterestGroupService()
        {
            GetAll();
        }

        public void Add(InterestGroup group)
        {
            // Убедимся, что Title не null
            if (string.IsNullOrWhiteSpace(group.Title))
            {
                throw new System.ArgumentException("Название группы не может быть пустым");
            }

            _db.InterestGroups.Add(group);
            _db.SaveChanges();
            GetAll();
        }

        public void Remove(InterestGroup group)
        {
            var groupToRemove = _db.InterestGroups.Find(group.Id);
            if (groupToRemove != null)
            {
                _db.InterestGroups.Remove(groupToRemove);
                _db.SaveChanges();
                GetAll();
            }
        }

        public void Update(InterestGroup group)
        {
            // Убедимся, что Title не null
            if (string.IsNullOrWhiteSpace(group.Title))
            {
                throw new System.ArgumentException("Название группы не может быть пустым");
            }

            var existingGroup = _db.InterestGroups.Find(group.Id);
            if (existingGroup != null)
            {
                existingGroup.Title = group.Title;
                existingGroup.Description = group.Description;

                _db.SaveChanges();
                GetAll();
            }
        }

        public bool IsTitleUnique(string title, int excludeId = 0)
        {
            if (string.IsNullOrWhiteSpace(title))
                return true;

            return !_db.InterestGroups.Any(g => g.Title == title && g.Id != excludeId);
        }
    }
}