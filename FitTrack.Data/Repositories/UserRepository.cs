using FitTrack.Core.Entities;
using FitTrack.Core.Interfaces;
using FitTrack.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Data.Repositories;

public class UserRepository : Repository<Member>, IUserRepository
{
    public UserRepository(FitTrackDbContext context) : base(context)
    {
    }

    public async Task<Member?> GetByEmailAsync(string email)
    {
        return await _context.Members.FirstOrDefaultAsync(m => m.Email == email);
    }

    public async Task<bool> EmailExistAsync(string email)
    {
        return await _context.Members.AnyAsync(m => m.Email == email);
    }
}
