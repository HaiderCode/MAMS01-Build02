// AuthorizationHelper.cs
using Mams.Core.Constants;

using System.Security.Claims;

namespace Mams.Core.Helpers
{
    /// <summary>
    /// Provides reusable authorization checks for roles and permissions.
    /// Enforces ActiveState and UserConfirmed consistently.
    /// </summary>
    public static class AuthorizationHelper
    {
        /// <summary>
        /// Base check: user must be authenticated, active, and confirmed.
        /// </summary>
        private static bool BaseAuthorized(ClaimsPrincipal user) =>
            user?.Identity is { IsAuthenticated: true }
            && user.HasClaim("ActiveState", "true")
            && user.HasClaim("UserConfirmed", "true");

        /// <summary>
        /// Checks if the user has a specific permission.
        /// </summary>
        public static bool HasPermission(ClaimsPrincipal user, string permission) =>
            BaseAuthorized(user)
            && user.HasClaim(ClaimTypesConstants.Permission, permission.Trim().ToLowerInvariant());

        /// <summary>
        /// Checks if the user has any of the given permissions.
        /// </summary>
        public static bool HasAnyPermission(ClaimsPrincipal user, params string[] permissions) =>
            BaseAuthorized(user)
            && permissions.Any(p => user.HasClaim(ClaimTypesConstants.Permission, p.Trim().ToLowerInvariant()));
    }
}
