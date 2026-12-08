
using System;
using System.Collections.Generic;
using System.Linq;
using BikeStoreDO;
using dbUser = BikeStore.User;

namespace BikeStore.Classes
{
    public class User : Person
    {
        public static User LoggedUser { get; private set; }

        public static bool IsLoggedIn =>
            LoggedUser != null && LoggedUser.IsAuthenticated;

        public int UserId { get; private set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public bool IsAuthenticated { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public DateTime ModifiedDate { get; private set; }
        public DateTime? LastLoginDate { get; private set; }

        public User()
        {
            Role = "Employee";
            IsActive = true;
            IsAuthenticated = false;
        }

        public static void InitializeDatabase()
        {
            UserDO.InitializeDatabase();
        }

        public bool Authenticate(string username, string password)
        {
            Logout();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            var user = UserDO.GetActiveUser(username);

            if (user == null)
            {
                return false;
            }

            if (!BCrypt.Net.BCrypt.Verify(
                password, user.PasswordHash))
            {
                return false;
            }

            user = UserDO.UpdateLastLogin(user.UserID);

            LoadUserInformation(user);

            IsAuthenticated = true;
            LoggedUser = this;

            return true;
        }

        private static void ValidateAdminAccess()
        {
            if (!IsLoggedIn)
            {
                throw new UnauthorizedAccessException(
                    "Authentication is required.");
            }

            var user = UserDO.GetUserByID(LoggedUser.UserId);

            if (user == null ||
                !user.IsActive ||
                user.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }
        }

        private void ValidateUserInformation()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                throw new ArgumentException(
                    "Username is required.");
            }

            if (string.IsNullOrWhiteSpace(FirstName))
            {
                throw new ArgumentException(
                    "First name is required.");
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                throw new ArgumentException(
                    "Last name is required.");
            }

            if (Role != "Admin" && Role != "Employee")
            {
                throw new ArgumentException(
                    "Invalid user role.");
            }
        }

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 12 ||
                password.Any(char.IsWhiteSpace))
            {
                throw new ArgumentException(
                    "Password must be at least 12 characters without spaces.");
            }
        }

        public void AddUser(string password)
        {
            ValidateAdminAccess();
            ValidateUserInformation();
            ValidatePassword(password);

            if (UserDO.UsernameExists(Username))
            {
                throw new InvalidOperationException(
                    "Username already exists.");
            }

            var newUser = new dbUser
            {
                Username = this.Username,
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(password),
                FirstName = this.FirstName,
                MiddleName = this.MiddleName,
                LastName = this.LastName,
                EmailAddress = this.EmailAddress,
                Phone = this.Phone,
                Role = this.Role,
                IsActive = this.IsActive,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            newUser = UserDO.AddUser(newUser);

            LoadUserInformation(newUser);
        }

        public void UpdateUser(string newPassword = null)
        {
            if (!IsLoggedIn)
                throw new UnauthorizedAccessException("Authentication is required.");

            var actor = UserDO.GetUserByID(LoggedUser.UserId);
            if (actor == null || !actor.IsActive ||
                (actor.UserID != UserId && actor.Role != "Admin"))
                throw new UnauthorizedAccessException("You can only update your own profile.");

            ValidateUserInformation();

            if (newPassword != null)
            {
                ValidatePassword(newPassword);
            }

            var existingUser = UserDO.GetUserByID(UserId)
                ?? throw new InvalidOperationException(
                    "User not found.");

            if (!string.Equals(Username, existingUser.Username, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "An existing username cannot be changed.");
            }

            if (UserId == LoggedUser.UserId &&
                (Role != existingUser.Role ||
                 IsActive != existingUser.IsActive))
            {
                throw new InvalidOperationException(
                    "You cannot change your own role or account status.");
            }

            if (existingUser.Role == "Admin" &&
                existingUser.IsActive &&
                (Role != "Admin" || !IsActive) &&
                !UserDO.AnotherActiveAdminExists(UserId))
            {
                throw new InvalidOperationException(
                    "You cannot remove the last active administrator.");
            }

            var updatedUser = new dbUser
            {
                UserID = UserId,
                Username = existingUser.Username,
                FirstName = FirstName,
                MiddleName = MiddleName,
                LastName = LastName,
                EmailAddress = EmailAddress,
                Phone = Phone,
                Role = Role,
                IsActive = IsActive,
                ModifiedDate = DateTime.Now
            };

            string passwordHash = null;

            if (newPassword != null)
            {
                passwordHash =
                    BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            var user = UserDO.UpdateUser(
                updatedUser, passwordHash);

            LoadUserInformation(user);
            if (LoggedUser.UserId == UserId)
                LoggedUser.LoadUserInformation(user);
        }

        public void DeleteUser()
        {
            ValidateAdminAccess();

            if (UserId == LoggedUser.UserId)
            {
                throw new InvalidOperationException(
                    "You cannot delete your own account.");
            }

            var user = UserDO.GetUserByID(UserId)
                ?? throw new InvalidOperationException(
                    "User not found.");

            if (user.Role == "Admin" &&
                user.IsActive &&
                !UserDO.AnotherActiveAdminExists(UserId))
            {
                throw new InvalidOperationException(
                    "You cannot delete the last active administrator.");
            }

            UserDO.DeleteUser(UserId);
        }

        public void ToggleUserStatus()
        {
            ValidateAdminAccess();

            if (UserId == LoggedUser.UserId)
            {
                throw new InvalidOperationException(
                    "You cannot change your own account status.");
            }

            var user = UserDO.GetUserByID(UserId)
                ?? throw new InvalidOperationException(
                    "User not found.");

            if (user.Role == "Admin" &&
                user.IsActive &&
                !UserDO.AnotherActiveAdminExists(UserId))
            {
                throw new InvalidOperationException(
                    "You cannot deactivate the last active administrator.");
            }

            user = UserDO.UpdateUserStatus(
                UserId, !user.IsActive);

            IsActive = user.IsActive;
            ModifiedDate = user.ModifiedDate;
        }

        public bool ChangePassword(
            string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            if (!IsLoggedIn || LoggedUser.UserId != UserId)
            {
                throw new UnauthorizedAccessException(
                    "You can only change your own password.");
            }

            ValidatePassword(newPassword);

            var user = UserDO.GetUserByID(UserId);

            if (user == null || !user.IsActive)
            {
                return false;
            }

            if (!BCrypt.Net.BCrypt.Verify(
                currentPassword, user.PasswordHash))
            {
                return false;
            }

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(newPassword);

            user = UserDO.UpdatePassword(
                UserId, passwordHash);

            ModifiedDate = user.ModifiedDate;

            return true;
        }

        public static List<User> GetUsers()
        {
            ValidateAdminAccess();

            var dbUsers = UserDO.GetUsers();

            List<User> users = new List<User>();

            foreach (var dbUser in dbUsers)
            {
                User user = new User();

                user.LoadUserInformation(dbUser);

                users.Add(user);
            }

            return users;
        }

        public bool GetUserInformation(int userID)
        {
            Logout();

            var user = UserDO.GetUserByID(userID);

            if (user == null)
            {
                return false;
            }

            LoadUserInformation(user);

            return true;
        }

        private void LoadUserInformation(dbUser user)
        {
            UserId = user.UserID;
            Username = user.Username;

            FirstName = user.FirstName;
            MiddleName = user.MiddleName;
            LastName = user.LastName;
            EmailAddress = user.EmailAddress;
            Phone = user.Phone;

            Role = user.Role;
            IsActive = user.IsActive;
            CreatedDate = user.CreatedDate;
            ModifiedDate = user.ModifiedDate;
            LastLoginDate = user.LastLoginDate;
        }

        public void Logout()
        {
            IsAuthenticated = false;

            if (LoggedUser == this)
            {
                LoggedUser = null;
            }
        }
    }
}