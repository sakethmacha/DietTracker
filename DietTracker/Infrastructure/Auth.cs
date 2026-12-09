using System;
using System.Web;
using System.Web.Security;

namespace DietTracker
{
    public static class Auth
    {
        private const string CacheKey = "Auth.CurrentUserId";

        public static bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;
            var ctx = HttpContext.Current;

            if (ctx == null || ctx.User == null || !(ctx.User.Identity is FormsIdentity) || !ctx.User.Identity.IsAuthenticated)
                return false;

            if (ctx.Items[CacheKey] is int cached)
            {
                userId = cached;
                return true;
            }

            int? resolved = UserRepository.GetActiveUserIdByEmail(ctx.User.Identity.Name);
            if (!resolved.HasValue)
                return false;

            ctx.Items[CacheKey] = resolved.Value;
            userId = resolved.Value;
            return true;
        }

        public static bool EnsureAuthenticated()
        {
            if (TryGetCurrentUserId(out _))
                return true;

            var ctx = HttpContext.Current;
            if (ctx != null)
            {
                if (ctx.User != null && ctx.User.Identity != null && ctx.User.Identity.IsAuthenticated)
                    SignOut();

                FormsAuthentication.RedirectToLoginPage();
                if (ctx.ApplicationInstance != null)
                    ctx.ApplicationInstance.CompleteRequest();
            }

            return false;
        }

        public static int CurrentUserId
        {
            get
            {
                var ctx = HttpContext.Current;

                if (ctx == null || ctx.User == null || !(ctx.User.Identity is FormsIdentity))
                    throw new HttpException(401, "Please sign in.");

                if (TryGetCurrentUserId(out int userId))
                    return userId;

                throw new HttpException(401, "User account is not active.");
            }
        }

        public static void SignIn(string email)
        {
            FormsAuthentication.SetAuthCookie(email.Trim().ToLowerInvariant(), false);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();

            var ctx = HttpContext.Current;
            var session = ctx != null ? ctx.Session : null;
            if (session != null)
            {
                session.Clear();
                session.Abandon();
            }
        }
    }
}