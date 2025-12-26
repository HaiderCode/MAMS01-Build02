// AuthorizationHelper.cs
using Mams.Core.Constants;

using System.Security.Claims;

namespace Mams.Core.Security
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
            && user.HasClaim(ClaimTypesConstants.Permission, permission);

        /// <summary>
        /// Checks if the user has any of the given permissions.
        /// </summary>
        public static bool HasAnyPermission(ClaimsPrincipal user, params string[] permissions) =>
            BaseAuthorized(user)
            && permissions.Any(p => user.HasClaim(ClaimTypesConstants.Permission, p));

        /// <summary>
        /// Checks if the user is in a specific role.
        /// </summary>
        public static bool IsInRole(ClaimsPrincipal user, string role) =>
            BaseAuthorized(user)
            && user.IsInRole(role);

        /// <summary>
        /// Checks if the user is in any of the given roles.
        /// </summary>
        public static bool IsInAnyRole(ClaimsPrincipal user, params string[] roles) =>
            BaseAuthorized(user)
            && roles.Any(r => user.IsInRole(r));

        /// <summary>
        /// Checks if the user is Admin or SuperUser.
        /// </summary>
        public static bool IsAdminOrSuperUser(ClaimsPrincipal user) =>
            IsInAnyRole(user, RolesConstants.Admin, RolesConstants.SuperUser);
    }
}
