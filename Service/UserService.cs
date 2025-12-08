using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Data;

namespace WPF_praktikaa7.Service
{
    public class UserService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            GetAll();
        }

        public void Add(User user)
        {
            // Проверка на уникальность логина
            if (_db.Users.Any(u => u.Login.ToLower() == user.Login.ToLower()))
            {
                throw new InvalidOperationException("Пользователь с таким логином уже существует");
            }

            // Проверка на уникальность email
            if (_db.Users.Any(u => u.Email.ToLower() == user.Email.ToLower()))
            {
                throw new InvalidOperationException("Пользователь с таким email уже существует");
            }

            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt,
                RoleId = user.RoleId,
                // Всегда создаем UserProfile с дефолтными значениями
                UserProfile = new UserProfile
                {
                    AvatarUrl = user.UserProfile?.AvatarUrl ?? "",
                    Phone = user.UserProfile?.Phone ?? 0,
                    Birthday = user.UserProfile?.Birthday ?? DateTime.Now,
                    Bio = user.UserProfile?.Bio ?? ""
                }
            };

            _db.Users.Add(_user);
            Commit();
            Users.Add(_user);
        }

        

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users
                        .Include(u => u.UserProfile)
                        .Include(u => u.Role)
                        .Include(u => u.UserInterestGroups)
                        .ThenInclude(uig => uig.InterestGroup)
                        .ToList();

            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Remove(User user)
        {
            // Загружаем пользователя с включенным профилем
            var userToDelete = _db.Users
                .Include(u => u.UserProfile)
                .FirstOrDefault(u => u.Id == user.Id);

            if (userToDelete != null)
            {
                // Сначала удаляем профиль, если он существует
                if (userToDelete.UserProfile != null)
                {
                    _db.UserProfiles.Remove(userToDelete.UserProfile);
                }

                // Затем удаляем пользователя
                _db.Users.Remove(userToDelete);

                if (Commit() > 0)
                {
                    if (Users.Contains(user))
                        Users.Remove(user);
                }
            }
        }

        // Метод для обновления пользователя (опционально)
        public void Update(User user)
        {
            var existingUser = _db.Users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                // Проверка уникальности логина (исключая текущего пользователя)
                if (_db.Users.Any(u => u.Id != user.Id && u.Login.ToLower() == user.Login.ToLower()))
                {
                    throw new InvalidOperationException("Пользователь с таким логином уже существует");
                }

                // Проверка уникальности email (исключая текущего пользователя)
                if (_db.Users.Any(u => u.Id != user.Id && u.Email.ToLower() == user.Email.ToLower()))
                {
                    throw new InvalidOperationException("Пользователь с таким email уже существует");
                }

                existingUser.Login = user.Login;
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.Password = user.Password;
                existingUser.CreatedAt = user.CreatedAt;

                Commit();

                // Обновляем в коллекции
                var userInCollection = Users.FirstOrDefault(u => u.Id == user.Id);
                if (userInCollection != null)
                {
                    Users.Remove(userInCollection);
                    Users.Add(existingUser);
                }
            }
        }
    }
}