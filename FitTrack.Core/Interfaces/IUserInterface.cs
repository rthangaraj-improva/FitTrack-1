using FitTrack.Core.Entities;
using FitTrack.Core.DTOs;

namespace FitTrack.Core.Interfaces;

public interface IUserRepository : IRepository<Member>{

    Task<Member?> GetByEmailAsync(string email);
    Task<bool> EmailExistAsync(string email);
}

public interface IUserService{

    Task<IEnumerable<Member>> GetAllMembersAsync();
    Task<Member?> GetMemberByIdAsync(int id);
    Task<Member?> GetMemberByEmailAsync(string email);
    Task<Member> CreateMemberAsync(Member member,string password);
    Task UpdateMemberAsync(int id,Member member);
    Task DeleteMemberAsync(int id);
    Task<string?> LoginAsync(LoginRequest request);
}

