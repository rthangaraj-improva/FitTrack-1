using FitTrack.Core.Entities;
using FitTrack.Core.Interfaces;
using FitTrack.Core.DTOs;

namespace FitTrack.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository userRepository, 
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<IEnumerable<Member>> GetAllMembersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<Member?> GetMemberByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<Member?> GetMemberByEmailAsync(string email)
    {
        return await _userRepository.GetByEmailAsync(email);
    }

    public async Task<Member> CreateMemberAsync(Member member, string password)
    {
        if (await _userRepository.EmailExistAsync(member.Email))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        member.HashPassword = _passwordHasher.HashPassword(password);
        await _userRepository.AddAsync(member);
        return member;
    }

    public async Task UpdateMemberAsync(int id, Member member)
    {
        var existing = await _userRepository.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException("Member not found.");

        existing.Name = member.Name;
        existing.Email = member.Email;
        await _userRepository.UpdateAsync(existing);
    }

    public async Task DeleteMemberAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }

    public async Task<string?> LoginAsync(LoginRequest request)
    {
        var member = await _userRepository.GetByEmailAsync(request.Email);
        if (member == null)
        {
            return null;
        }

        if (!_passwordHasher.VerifyPassword(request.Password, member.HashPassword))
        {
            return null;
        }

        return _jwtService.GenerateToken(member);
    }
}