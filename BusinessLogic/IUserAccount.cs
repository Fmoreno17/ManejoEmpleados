using Model.DTO;
using Model.Responses;

namespace BusinessLogic
{
    public interface IUserAccount
    {
        Task<GeneralResponse> CreateAsync(Registro user);
        Task<LoginResponse> SignInAsync(Login user);
        Task<LoginResponse> RefreshTokenAsync(RecargarToken token);
    }
}
