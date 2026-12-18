using System;
using System.Linq;
using HousingAuthorization.Model;

namespace HousingAuthorization.Services
{
    internal static class AuthorizationData
    {
        public static void RecordAttempt(string login, bool isSuccess, string failReason)
        {
            using (var db = new HousingContext())
            {
                db.LoginHistory.AddObject(new LoginHistory
                {
                    UserLogin = login,
                    AttemptTime = DateTime.Now,
                    IsSuccess = isSuccess,
                    FailReason = failReason
                });
                db.SaveChanges();
            }
        }

        public static Users FindUser(string login, string passwordHash)
        {
            using (var db = new HousingContext())
            {
                // Загружаем ФИО и роль, пока открыт контекст.
                return db.Users.Include("Accounts").Include("Roles")
                    .FirstOrDefault(u => u.Login == login && u.PasswordHash == passwordHash);
            }
        }
    }
}
