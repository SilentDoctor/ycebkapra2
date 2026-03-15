using System;
using System.Collections.Generic;
using Npgsql;
using ArendaApp.Models;

namespace ArendaApp.Services
{
    /// <summary>
    /// Авторизация, смена пароля, управление пользователями.
    /// </summary>
    public class UserService
    {
        private const int MaxFailed         = 3;
        private const int InactiveDaysLimit = 30;

        // ─────────────────────────────────────────────
        // АВТОРИЗАЦИЯ
        // ─────────────────────────────────────────────

        /// <summary>
        /// Авторизация пользователя.
        /// Возвращает User при успехе или null + errorMessage при ошибке.
        /// </summary>
        public User? Authenticate(string login, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            using var conn = DatabaseService.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT u.id, u.login, u.password_hash, u.role_id, r.name,
                       u.is_blocked, u.failed_attempts, u.last_login_at,
                       u.is_first_login, u.created_at
                FROM users u
                JOIN roles r ON r.id = u.role_id
                WHERE u.login = @login";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("login", login);
            using var rdr = cmd.ExecuteReader();

            if (!rdr.Read())
            {
                errorMessage = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
                return null;
            }

            var user = ReadUser(rdr);
            rdr.Close();

            // Проверка блокировки по неактивности (30 дней)
            if (!user.IsBlocked && user.LastLoginAt.HasValue &&
                (DateTime.Now - user.LastLoginAt.Value).TotalDays > InactiveDaysLimit)
            {
                SetBlocked(user.Id, true, conn);
                user.IsBlocked = true;
            }

            if (user.IsBlocked)
            {
                errorMessage = "Вы заблокированы. Обратитесь к администратору";
                return null;
            }

            bool ok = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!ok)
            {
                int attempts = user.FailedAttempts + 1;
                if (attempts >= MaxFailed)
                {
                    SetBlocked(user.Id, true, conn);
                    errorMessage = "Вы заблокированы. Обратитесь к администратору";
                }
                else
                {
                    UpdateFailedAttempts(user.Id, attempts, conn);
                    errorMessage = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
                }
                return null;
            }

            ResetAfterLogin(user.Id, conn);
            return user;
        }

        // ─────────────────────────────────────────────
        // СМЕНА ПАРОЛЯ
        // ─────────────────────────────────────────────

        /// <summary>Смена пароля пользователя с проверками.</summary>
        public bool ChangePassword(int userId, string currentPwd, string newPwd,
                                   string confirmPwd, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(newPwd))
            {
                errorMessage = "Новый пароль не может быть пустым";
                return false;
            }
            if (newPwd != confirmPwd)
            {
                errorMessage = "Новый пароль и подтверждение не совпадают";
                return false;
            }

            using var conn = DatabaseService.CreateConnection();
            conn.Open();

            var hashCmd = new NpgsqlCommand("SELECT password_hash FROM users WHERE id=@id", conn);
            hashCmd.Parameters.AddWithValue("id", userId);
            var hash = hashCmd.ExecuteScalar()?.ToString();

            if (hash == null || !BCrypt.Net.BCrypt.Verify(currentPwd, hash))
            {
                errorMessage = "Текущий пароль введён неверно";
                return false;
            }

            string newHash = BCrypt.Net.BCrypt.HashPassword(newPwd, workFactor: 11);
            var upd = new NpgsqlCommand(
                "UPDATE users SET password_hash=@h, is_first_login=FALSE, last_login_at=NOW() WHERE id=@id", conn);
            upd.Parameters.AddWithValue("h", newHash);
            upd.Parameters.AddWithValue("id", userId);
            upd.ExecuteNonQuery();
            return true;
        }

        // ─────────────────────────────────────────────
        // УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ (для администратора)
        // ─────────────────────────────────────────────

        /// <summary>Получить всех пользователей.</summary>
        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = DatabaseService.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT u.id, u.login, u.password_hash, u.role_id, r.name,
                       u.is_blocked, u.failed_attempts, u.last_login_at,
                       u.is_first_login, u.created_at
                FROM users u
                JOIN roles r ON r.id = u.role_id
                ORDER BY u.id";

            using var rdr = new NpgsqlCommand(sql, conn).ExecuteReader();
            while (rdr.Read())
                list.Add(ReadUser(rdr));
            return list;
        }

        /// <summary>Добавить нового пользователя. Проверяет уникальность логина.</summary>
        public bool AddUser(string login, string password, int roleId, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(login))
            {
                errorMessage = "Логин не может быть пустым";
                return false;
            }

            using var conn = DatabaseService.CreateConnection();
            conn.Open();

            var chkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM users WHERE login=@l", conn);
            chkCmd.Parameters.AddWithValue("l", login);
            long cnt = (long)(chkCmd.ExecuteScalar() ?? 0L);
            if (cnt > 0)
            {
                errorMessage = $"Пользователь с логином «{login}» уже существует";
                return false;
            }

            string hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
            var ins = new NpgsqlCommand(
                "INSERT INTO users (login, password_hash, role_id) VALUES (@l, @h, @r)", conn);
            ins.Parameters.AddWithValue("l", login);
            ins.Parameters.AddWithValue("h", hash);
            ins.Parameters.AddWithValue("r", roleId);
            ins.ExecuteNonQuery();
            return true;
        }

        /// <summary>Изменить данные пользователя, снять/поставить блокировку.</summary>
        public bool UpdateUser(int userId, string newLogin, int roleId,
                               bool isBlocked, out string errorMessage)
        {
            errorMessage = string.Empty;
            using var conn = DatabaseService.CreateConnection();
            conn.Open();

            var chkCmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM users WHERE login=@l AND id<>@id", conn);
            chkCmd.Parameters.AddWithValue("l", newLogin);
            chkCmd.Parameters.AddWithValue("id", userId);
            long cnt = (long)(chkCmd.ExecuteScalar() ?? 0L);
            if (cnt > 0)
            {
                errorMessage = $"Логин «{newLogin}» уже занят";
                return false;
            }

            var upd = new NpgsqlCommand(@"
                UPDATE users
                SET login = @l,
                    role_id = @r,
                    is_blocked = @b,
                    failed_attempts = CASE WHEN @b = FALSE THEN 0 ELSE failed_attempts END
                WHERE id = @id", conn);
            upd.Parameters.AddWithValue("l", newLogin);
            upd.Parameters.AddWithValue("r", roleId);
            upd.Parameters.AddWithValue("b", isBlocked);
            upd.Parameters.AddWithValue("id", userId);
            upd.ExecuteNonQuery();
            return true;
        }

        /// <summary>Получить список ролей.</summary>
        public List<(int Id, string Name)> GetRoles()
        {
            var list = new List<(int, string)>();
            using var conn = DatabaseService.CreateConnection();
            conn.Open();
            using var rdr = new NpgsqlCommand("SELECT id, name FROM roles ORDER BY id", conn).ExecuteReader();
            while (rdr.Read())
                list.Add((rdr.GetInt32(0), rdr.GetString(1)));
            return list;
        }

        // ─────────────────────────────────────────────
        // ВСПОМОГАТЕЛЬНЫЕ ПРИВАТНЫЕ МЕТОДЫ
        // ─────────────────────────────────────────────

        private static User ReadUser(NpgsqlDataReader r) => new User
        {
            Id             = r.GetInt32(0),
            Login          = r.GetString(1),
            PasswordHash   = r.GetString(2),
            RoleId         = r.GetInt32(3),
            RoleName       = r.GetString(4),
            IsBlocked      = r.GetBoolean(5),
            FailedAttempts = r.GetInt32(6),
            LastLoginAt    = r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7),
            IsFirstLogin   = r.GetBoolean(8),
            CreatedAt      = r.GetDateTime(9)
        };

        private static void SetBlocked(int id, bool blocked, NpgsqlConnection conn)
        {
            var cmd = new NpgsqlCommand("UPDATE users SET is_blocked=@b WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("b", blocked);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        private static void UpdateFailedAttempts(int id, int count, NpgsqlConnection conn)
        {
            var cmd = new NpgsqlCommand("UPDATE users SET failed_attempts=@c WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("c", count);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        private static void ResetAfterLogin(int id, NpgsqlConnection conn)
        {
            var cmd = new NpgsqlCommand(
                "UPDATE users SET failed_attempts=0, last_login_at=NOW() WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
