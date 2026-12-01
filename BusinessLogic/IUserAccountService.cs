using Model.DTO;
using Model.Responses;

namespace BusinessLogic
{
    internal interface IUserAccountService
    {
        Task<GeneralResponse> CreateAsync(Registro user);
        Task<LoginResponse> SignInAsync(Login user);
        Task<LoginResponse> RefreshTokenAsync(RecargarToken token);
    }
}
