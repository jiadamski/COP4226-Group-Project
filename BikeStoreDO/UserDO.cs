
using BikeStore;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using dbUser = BikeStore.User;

namespace BikeStoreDO
{
    public class UserDO
    {
        public static void InitializeDatabase()
        {
            using (var db = new BikeStoreEntities())
            {
                db.Users.Any();
            }
        }
        public static dbUser GetActiveUser(string username)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Users.AsNoTracking().FirstOrDefault(u => u.Username == username && u.IsActive);
            }
        }

        public static dbUser GetUserByID(int userId)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Users.AsNoTracking()
                    .FirstOrDefault(u => u.UserID == userId);
            }
        }

        public static List<dbUser> GetUsers()
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Users.AsNoTracking()
                    .OrderBy(u => u.UserID)
                    .ToList();
            }
        }

        public static bool UsernameExists(
            string username, int? excludedUserId = null)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Users.Any(u =>
                    u.Username == username &&
                    (!excludedUserId.HasValue ||
                     u.UserID != excludedUserId.Value));
            }
        }

        public static bool AnotherActiveAdminExists(int userId)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Users.Any(u =>
                    u.UserID != userId &&
                    u.Role == "Admin" &&
                    u.IsActive);
            }
        }

        public static dbUser AddUser(dbUser user)
        {
            using (var db = new BikeStoreEntities())
            {
                db.Users.Add(user);
                db.SaveChanges();

                return user;
            }
        }

        public static dbUser UpdateUser(
            dbUser updatedUser, string passwordHash = null)
        {
            using (var db = new BikeStoreEntities())
            {
                var user = db.Users.Find(updatedUser.UserID)
                    ?? throw new InvalidOperationException(
                        "User not found.");

                if (!string.Equals(user.Username, updatedUser.Username, StringComparison.Ordinal))
                    throw new InvalidOperationException("An existing username cannot be changed.");
                user.FirstName = updatedUser.FirstName;
                user.MiddleName = updatedUser.MiddleName;
                user.LastName = updatedUser.LastName;
                user.EmailAddress = updatedUser.EmailAddress;
                user.Phone = updatedUser.Phone;
                user.Role = updatedUser.Role;
                user.IsActive = updatedUser.IsActive;
                user.ModifiedDate = updatedUser.ModifiedDate;

                if (passwordHash != null)
                {
                    user.PasswordHash = passwordHash;
                }

                db.SaveChanges();

                return user;
            }
        }

        public static void DeleteUser(int userId)
        {
            using (var db = new BikeStoreEntities())
            {
                var user = db.Users.Find(userId)
                    ?? throw new InvalidOperationException(
                        "User not found.");

                db.Users.Remove(user);
                db.SaveChanges();
            }
        }

        public static dbUser UpdateUserStatus(
            int userId, bool isActive)
        {
            using (var db = new BikeStoreEntities())
            {
                var user = db.Users.Find(userId)
                    ?? throw new InvalidOperationException(
                        "User not found.");

                user.IsActive = isActive;
                user.ModifiedDate = DateTime.Now;

                db.SaveChanges();

                return user;
            }
        }

        public static dbUser UpdatePassword(
            int userId, string passwordHash)
        {
            using (var db = new BikeStoreEntities())
            {
                var user = db.Users.Find(userId)
                    ?? throw new InvalidOperationException(
                        "User not found.");

                user.PasswordHash = passwordHash;
                user.ModifiedDate = DateTime.Now;

                db.SaveChanges();

                return user;
            }
        }

        public static dbUser UpdateLastLogin(int userId)
        {
            using (var db = new BikeStoreEntities())
            {
                var user = db.Users.Find(userId)
                    ?? throw new InvalidOperationException(
                        "User not found.");

                if (!user.IsActive)
                {
                    throw new UnauthorizedAccessException(
                        "The user account is inactive.");
                }

                user.LastLoginDate = DateTime.Now;

                db.SaveChanges();

                return user;
            }
        }
    }
}
