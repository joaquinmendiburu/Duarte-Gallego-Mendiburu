namespace DarkKitchen.WebAPI.Filters.Authentication;

public enum Item
{
    /// <summary>
    /// Usuario autenticado en la sesión actual, almacenado por AuthenticationFilter.
    /// </summary>
    UserLogged,

    /// <summary>
    /// Token de la sesión activa, utilizado por SessionsController para invalidar la sesión en el logout.
    /// </summary>
    SessionToken
}
