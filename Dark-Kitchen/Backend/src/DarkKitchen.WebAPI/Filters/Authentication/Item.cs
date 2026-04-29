namespace DarkKitchen.WebAPI.Filters.Authentication;

public enum Item
{
    /// <summary>
    /// Authenticated user, used by AuthenticationFilter to set the HttpContext.User and by AuthorizeAttribute to check if the user is authenticated.
    /// </summary>
    UserLogged,

    /// <summary>
    /// Token of the active session, used by SessionsController to invalidate the session on logout.
    /// </summary>
    SessionToken
}
