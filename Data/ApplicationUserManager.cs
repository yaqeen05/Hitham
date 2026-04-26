using Hitham.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class ApplicationUserManager : UserManager<UserModel>
{
    public ApplicationUserManager(
        IUserStore<UserModel> store,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<UserModel> passwordHasher,
        IEnumerable<IUserValidator<UserModel>> userValidators,
        IEnumerable<IPasswordValidator<UserModel>> passwordValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<ApplicationUserManager> logger
    ) : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
    }

    // Override FindByIdAsync to use 'long' as the ID type
    public async Task<UserModel?> FindByIdAsync(long userId)
    {
        return await Users.FirstOrDefaultAsync(u => u.Id == userId);  // Uses 'long' instead of 'string'
    }
}
