using FitTrack.Core.Entities;

namespace FitTrack.Core.Interfaces;

public interface IJwtService
{
    string GenerateToken(Member member);
}
