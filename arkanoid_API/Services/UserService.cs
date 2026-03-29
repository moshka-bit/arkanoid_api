using _1_practice_API.Requests;
using arkanoid_API.DatabaseContext;
using arkanoid_API.Interfaces;
using arkanoid_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace arkanoid_API.Services;

public class UserService : IUserService
{
    private readonly ContextDb _context;
    public UserService(ContextDb context)
    {
        _context = context;
    }

    public async Task<IActionResult> RegistrationNewUserAsync(RegistringUser registringUser)
    {
        if (string.IsNullOrEmpty(registringUser.Name))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Имя не может быть пустым"
            });
        }
        
        if (string.IsNullOrEmpty(registringUser.Login))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Логин не может быть пустым"
            });
        }
        
        if (string.IsNullOrEmpty(registringUser.Password))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Пароль не может быть пустым"
            });
        }
        
        var theSameEmail = await _context.Users.FirstOrDefaultAsync(u => u.Login.ToLower() == registringUser.Login.ToLower());

        if (theSameEmail != null)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Пользователь с таким login уже существует"
            });
        }
        
        var user = new User()
        {
            Name = registringUser.Name,
            Login = registringUser.Login,
            Password =  registringUser.Password,
            Money = 0,
            BallSkinId = 1 // автоматически экипирован первый скин
        };
        
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var userBallSkin = new User_BallSkin()
        {
            UserId = user.Id,
            BallSkinId = 1 // даём стандартный скин
        };
        
        await _context.User_BallSkins.AddAsync(userBallSkin);
        await _context.SaveChangesAsync();
        
        return new OkObjectResult(new
        {
            status = true
        });
    }

    public async Task<IActionResult> AuthUserAsync(authUser authUser)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == authUser.Login && u.Password == authUser.Password);
        
        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого пользователя"
            });
        };
        
        return new OkObjectResult(new
        {
            userId = user.Id,
            userName =  user.Name,
            status = true
        });
    }

    public async Task<IActionResult> GetMoneyByUserId(int userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого пользователя с таким id"
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            money = user.Money
        });
    }

    public async Task<IActionResult> AddMoneyToUser(int userId, int money)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого пользователя с таким id"
            });
        }

        if (money < 0)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Сумма не может быть отрицательной"
            });
        }
        
        user.Money += money;
        
        await _context.SaveChangesAsync();

        return new OkObjectResult(new
        {
            status = true
        });
    }

    public async Task<IActionResult> GetAllSkinsAndEquippedByUserId(int userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого пользователя с таким id"
            });
        }

        var usersSkins = await _context.User_BallSkins.Where(uB => uB.UserId == user.Id).Select(uB => uB.BallSkinId).ToListAsync();
        
        return new OkObjectResult(new
        {
            status = true,
            data = new {skins = usersSkins},
            equippedSkin = user.BallSkinId
        });
    }

    public async Task<IActionResult> BuySkin(int userId, int skinId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого пользователя с таким id"
            });
        }
        
        var skin = await _context.BallSkins.FirstOrDefaultAsync(s => s.Id == skinId);
        
        if (skin == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого скина с таким id"
            });
        }

        if (user.Money < skin.Price)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Недостаточно денежных средств для покупки скина"
            });
        }
        
        var boughtSkin = await _context.User_BallSkins.FirstOrDefaultAsync(u => u.UserId == user.Id && u.BallSkinId == skin.Id);

        if (boughtSkin != null)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Этот скин уже куплен"
            });
        }
        
        user.Money -= skin.Price;
        
        var userBallSkin = new User_BallSkin()
        {
            UserId = user.Id,
            BallSkinId = skin.Id
        };
        
        await _context.User_BallSkins.AddAsync(userBallSkin);
        await _context.SaveChangesAsync();
        
        return new OkObjectResult(new
        {
            status = true
        });
    }

    public async Task<IActionResult> EquipSkin(int userId, int skinId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого пользователя с таким id"
            });
        }
        
        var skin = await _context.BallSkins.FirstOrDefaultAsync(s => s.Id == skinId);
        if (skin == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Нет такого скина с таким id"
            });
        }

        user.BallSkinId = skinId;
        
        await _context.SaveChangesAsync();
        
        return new OkObjectResult(new {
            status = true
        });
    }
}