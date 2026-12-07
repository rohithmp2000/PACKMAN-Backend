using System.Data;
using System.Security.Cryptography;
using System.Text;
using AuthAPI.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.AuthDTO;
using PackmanOrderApi.Repos.IRepository;

namespace PackmanOrderApi.Repos.Repository;

public class AuthRepository : IAuthRepository
{
    private readonly IDBService dbService;
    private readonly PasswordHasher<AuthUserRecordDTO> _passwordHasher = new();

    public AuthRepository(IDBService _dbService)
    {
        dbService = _dbService;
    }

    public async Task<AuthUserRecordDTO?> GetUserByUsernameAsync(string username)
    {
        AuthUserRecordDTO? model = null;

        List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Username", username)
        };

        await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Auth_GetUserByUsername]", parameters))
        {
            model = GetAuthUserModel(dr);
        }

        return model;
    }

    public async Task<UserResponseDTO?> GetUserByIdAsync(int id)
    {
        UserResponseDTO? model = null;

        List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Id", id)
        };

        await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Auth_GetUserById]", parameters))
        {
            model = GetUserModel(dr);
        }

        return model;
    }

    public bool VerifyPassword(AuthUserRecordDTO user, string password)
    {
        if (string.IsNullOrEmpty(user.PasswordHash))
            return false;

        // Support SHA-256 hex seeded by init_database.sql (64 hex chars)
        if (user.PasswordHash.Length == 64 && !user.PasswordHash.StartsWith("AQAAAA", StringComparison.Ordinal))
        {
            var bytes = SHA256.HashData(Encoding.Unicode.GetBytes(password));
            var hex = Convert.ToHexString(bytes).ToLowerInvariant();
            if (string.Equals(hex, user.PasswordHash, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        // Support ASP.NET Identity PasswordHasher format
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }

    private AuthUserRecordDTO GetAuthUserModel(IDataRecord dr)
    {
        return new AuthUserRecordDTO
        {
            Id = dr.GetInt32("Id") ?? 0,
            Username = dr.GetString("Username") ?? string.Empty,
            PasswordHash = dr.GetString("PasswordHash") ?? string.Empty,
            FullName = dr.GetString("FullName") ?? string.Empty,
            Role = dr.GetString("Role") ?? string.Empty,
            CreatedAt = dr.GetDateTime("CreatedAt") ?? DateTime.UtcNow
        };
    }

    private UserResponseDTO GetUserModel(IDataRecord dr)
    {
        return new UserResponseDTO
        {
            Id = dr.GetInt32("Id") ?? 0,
            Username = dr.GetString("Username") ?? string.Empty,
            FullName = dr.GetString("FullName") ?? string.Empty,
            Role = dr.GetString("Role") ?? string.Empty
        };
    }
}
