using DarkKitchen.Domain.Entities;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

public class DarkKitchenControllerBase : ControllerBase
{
    protected User GetUserLogged() => (User)HttpContext.Items[Item.UserLogged]!;
}
