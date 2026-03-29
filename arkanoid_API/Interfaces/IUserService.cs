using _1_practice_API.Requests;
using Microsoft.AspNetCore.Mvc;

namespace arkanoid_API.Interfaces;

public interface IUserService
{
    Task<IActionResult> RegistrationNewUserAsync(RegistringUser registringUser);
    Task<IActionResult> AuthUserAsync(authUser authUser);
    Task<IActionResult> GetMoneyByUserId(int userId);
    Task<IActionResult> AddMoneyToUser(int userId, int money);
    Task<IActionResult> GetAllSkinsAndEquippedByUserId(int userId);
    Task<IActionResult> BuySkin(int userId, int skinId);
    Task<IActionResult> EquipSkin(int userId, int skinId);
}