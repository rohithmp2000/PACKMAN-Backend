using PackmanOrderApi.DTOs.AuthDTO;

namespace PackmanOrderApi.Repos.IRepository;

public interface IAuthRepository
{
    Task<AuthUserRecordDTO?> GetUserByUsernameAsync(string username);
    Task<UserResponseDTO?> GetUserByIdAsync(int id);
    bool VerifyPassword(AuthUserRecordDTO user, string password);
}
