using Microsoft.EntityFrameworkCore;
using PharmacySystem.Application.Interfaces.Repositories;
using PharmacySystem.Infrastructure.Persistence.Context;
using UserEntity = PharmacySystem.Domain.Entities.User;

namespace PharmacySystem.Infrastructure.Repositories.User;
    public sealed class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

    public Task<UserEntity?> GetByEmailAsync(
  string email,
  CancellationToken cancellationToken = default)
    {

        return _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Email == email,
                cancellationToken);
    }

    public Task<UserEntity?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken = default)
        {

            return _context.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x => x.UserName == userName,
                    cancellationToken);
        }

    public async Task AddAsync(
 UserEntity user,
 CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(
            user,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

}

