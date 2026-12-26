using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace UnitTestProject
{
    #region Классы бизнес-логики и модели системы

    public class TokenValidationResult
    {
        public bool IsValid { get; set; }
        public int UserId { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class TokenValidator
    {
        private readonly string _secretKey;
        private readonly int _lifetimeSeconds;

        public TokenValidator(string secretKey, int lifetimeSeconds = 15)
        {
            _secretKey = secretKey;
            _lifetimeSeconds = lifetimeSeconds;
        }

        public TokenValidationResult Validate(string token, long currentUnixTimestamp)
        {
            if (string.IsNullOrWhiteSpace(token))
                return new TokenValidationResult { IsValid = false, ErrorMessage = "Некорректный формат токена" };

            var parts = token.Split(':');
            if (parts.Length != 3 || !int.TryParse(parts[0], out int userId) || !long.TryParse(parts[1], out long tokenTimestamp))
                return new TokenValidationResult { IsValid = false, ErrorMessage = "Некорректный формат токена" };

            if (userId <= 0)
                return new TokenValidationResult { IsValid = false, ErrorMessage = "Некорректный идентификатор пользователя" };

            string receivedSignature = parts[2];
            string payload = $"{userId}:{tokenTimestamp}";

            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
                string expectedSignature = Convert.ToBase64String(hash);

                if (receivedSignature != expectedSignature)
                    return new TokenValidationResult { IsValid = false, ErrorMessage = "Недействительная криптографическая подпись" };
            }

            if (currentUnixTimestamp - tokenTimestamp > _lifetimeSeconds)
                return new TokenValidationResult { IsValid = false, ErrorMessage = "Срок действия QR-токена истек" };

            return new TokenValidationResult { IsValid = true, UserId = userId, ErrorMessage = null };
        }
    }

    public class RoleAccessPolicy
    {
        public bool CanAccess(string role, string route)
        {
            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(route))
                return false;

            switch (role)
            {
                case "Anonymous":
                    return route == "/login" || route == "/forgot-password";
                case "Student":
                case "Teacher":
                case "Employee":
                    return route == "/my-qr";
                case "Guard":
                    return route == "/scanner";
                case "Admin":
                    return route == "/admin";
                default:
                    return false;
            }
        }
    }

    public class AccessLogDto
    {
        public int Id { get; set; }
        public string FIO { get; set; }
        public string Group { get; set; }
        public bool IsAllowed { get; set; }
    }

    public class LogFilterService
    {
        public IEnumerable<AccessLogDto> ApplyFilter(IEnumerable<AccessLogDto> logs, string statusFilter, string searchQuery)
        {
            if (logs == null)
                return Enumerable.Empty<AccessLogDto>();

            var query = logs;

            if (statusFilter == "Allowed")
                query = query.Where(l => l.IsAllowed);
            else if (statusFilter == "Denied")
                query = query.Where(l => !l.IsAllowed);

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                string lowerSearch = searchQuery.Trim().ToLower();
                query = query.Where(l =>
                    (l.FIO != null && l.FIO.ToLower().Contains(lowerSearch)) ||
                    (l.Group != null && l.Group.ToLower().Contains(lowerSearch)));
            }

            return query;
        }
    }

    #endregion

    [TestClass]
    public class AccessControlTests
    {
        private const string TestSecretKey = "SuperSecretKeyForEducationalOrg2026!";

        private string GenerateQrToken(int userId, long timestamp, string secretKey)
        {
            string payload = $"{userId}:{timestamp}";
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
                string signature = Convert.ToBase64String(hash);
                return $"{payload}:{signature}";
            }
        }

        // Положительный 1: Успешная валидация свежего QR-токена (прошло 5 сек из 15)
        [TestMethod]
        public void Positive1_ValidateToken_ValidAndFresh_ReturnsTrue()
        {
            var validator = new TokenValidator(TestSecretKey, lifetimeSeconds: 15);
            long createdTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string token = GenerateQrToken(userId: 42, createdTimestamp, TestSecretKey);

            var result = validator.Validate(token, createdTimestamp + 5);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(42, result.UserId);
            Assert.IsNull(result.ErrorMessage);
        }

        // Положительный 2: Валидация токена на верхней границе срока жизни (ровно 15-я секунда)
        [TestMethod]
        public void Positive2_ValidateToken_OnExact15SecondBoundary_ReturnsTrue()
        {
            var validator = new TokenValidator(TestSecretKey, lifetimeSeconds: 15);
            long createdTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string token = GenerateQrToken(userId: 10, createdTimestamp, TestSecretKey);

            var result = validator.Validate(token, createdTimestamp + 15);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(10, result.UserId);
        }

        // Положительный 3: Разрешение доступа студента к странице электронного пропуска (/my-qr)
        [TestMethod]
        public void Positive3_CanAccessRoute_StudentToMyQr_ReturnsTrue()
        {
            var policy = new RoleAccessPolicy();

            bool hasAccess = policy.CanAccess("Student", "/my-qr");

            Assert.IsTrue(hasAccess);
        }

        // Положительный 4: Разрешение доступа охранника к сканеру (/scanner) и админа к панели (/admin)
        [TestMethod]
        public void Positive4_CanAccessRoute_GuardAndAdminToOwnPages_ReturnsTrue()
        {
            var policy = new RoleAccessPolicy();

            bool guardAccess = policy.CanAccess("Guard", "/scanner");
            bool adminAccess = policy.CanAccess("Admin", "/admin");

            Assert.IsTrue(guardAccess);
            Assert.IsTrue(adminAccess);
        }

        // Положительный 5: Фильтрация журнала проходов по статусу "Только разрешенные" и поиск по ФИО
        [TestMethod]
        public void Positive5_FilterLogs_AllowedAndSearchByFIO_ReturnsMatchingRecord()
        {
            var logs = new List<AccessLogDto>
            {
                new AccessLogDto { Id = 1, FIO = "Иванов Иван Иванович", Group = "ИС-41", IsAllowed = true },
                new AccessLogDto { Id = 2, FIO = "Петрова Анна Сергеевна", Group = "БС-21", IsAllowed = false },
                new AccessLogDto { Id = 3, FIO = "Иванова Мария Петровна", Group = "ИС-41", IsAllowed = false }
            };
            var filterService = new LogFilterService();

            var result = filterService.ApplyFilter(logs, statusFilter: "Allowed", searchQuery: "иванов").ToList();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1, result[0].Id);
            Assert.IsTrue(result[0].IsAllowed);
        }

        // Отрицательный 1: Отказ при сканировании просроченного токена (16 секунд > 15 секунд)
        [TestMethod]
        public void Negative1_ValidateToken_ExpiredOver15Seconds_ReturnsFalse()
        {
            var validator = new TokenValidator(TestSecretKey, lifetimeSeconds: 15);
            long createdTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string token = GenerateQrToken(userId: 42, createdTimestamp, TestSecretKey);

            var result = validator.Validate(token, createdTimestamp + 16);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Срок действия QR-токена истек", result.ErrorMessage);
        }

        // Отрицательный 2: Отказ при попытке подмены UserId в токене
        [TestMethod]
        public void Negative2_ValidateToken_TamperedUserId_ReturnsFalse()
        {
            var validator = new TokenValidator(TestSecretKey, lifetimeSeconds: 15);
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string validToken = GenerateQrToken(userId: 42, timestamp, TestSecretKey);

            string[] parts = validToken.Split(':');
            string tamperedToken = $"1:{parts[1]}:{parts[2]}";

            var result = validator.Validate(tamperedToken, timestamp + 2);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Недействительная криптографическая подпись", result.ErrorMessage);
        }

        // Отрицательный 3: Отказ при передаче токена в некорректном формате (без подписи)
        [TestMethod]
        public void Negative3_ValidateToken_MalformedFormat_ReturnsFalse()
        {
            var validator = new TokenValidator(TestSecretKey, lifetimeSeconds: 15);
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var result = validator.Validate("42:1798012345", now);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Некорректный формат токена", result.ErrorMessage);
        }
        // Отрицательный 4: Блокировка попытки студента открыть панель администратора (/admin)
        [TestMethod]
        public void Negative4_CanAccessRoute_StudentToAdmin_ReturnsFalse()
        {
            var policy = new RoleAccessPolicy();
            bool hasAccess = policy.CanAccess("Student", "/admin");
            Assert.IsFalse(hasAccess);
        }
        // Отрицательный 5: Поиск в журнале по несуществующему пользователю возвращает пустой список
        [TestMethod]
        public void Negative5_FilterLogs_NonExistentUser_ReturnsEmptyList()
        {
            var logs = new List<AccessLogDto>
            {
                new AccessLogDto { Id = 1, FIO = "Иванов Иван Иванович", Group = "ИС-41", IsAllowed = true },
                new AccessLogDto { Id = 2, FIO = "Петрова Анна Сергеевна", Group = "БС-21", IsAllowed = false }
            };
            var filterService = new LogFilterService();

            var result = filterService.ApplyFilter(logs, statusFilter: "All", searchQuery: "НесуществующийСтудент").ToList();

            Assert.AreEqual(0, result.Count);
        }
    }
}

