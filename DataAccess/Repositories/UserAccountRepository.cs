using BusinessLogic;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic;
using Model.DTO;
using Model.Responses;
using Model.Entidades;
using DataAccess.Helper;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.CodeDom.Compiler;
using System.Security.Cryptography;
using DataAccess.Data;


namespace DataAccess.Repositories
{
    public class UserAccountRepository(IOptions<JwtSection> config, AppDbContext appDbContext) : IUserAccount
    {
        public async Task<GeneralResponse> CreateAsync(Registro usuario)
        {
            if (usuario is null) return new GeneralResponse(false, "Modelo vacío");

            var checkUser = await FindUserByEmail(usuario.Correo!);
            if (checkUser != null) return new GeneralResponse(false, "El usuario ya se encuentra registrado");

            //Guardar usuario
            var applicationUser = await AddToDatabase(new UsuarioApp()
            {
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                Contrasena = BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena)
            });

            var CheckAdminRole = await appDbContext.RolSistemas.FirstOrDefaultAsync(_ => _.Nombre!.Equals(Helpers.Constants.Admin));
            if (CheckAdminRole is null)
            {
                var createAdminRole = await AddToDatabase(new RolSistema() { Nombre = Helpers.Constants.Admin });
                await AddToDatabase(new RolUsuario() { IdRol = createAdminRole.Id, IdUsuario = applicationUser.Id });
                return new GeneralResponse(true, "Cuenta creada");
            }

            var CheckUserRole = await appDbContext.RolSistemas.FirstOrDefaultAsync(_ => _.Nombre!.Equals(Helpers.Constants.User));
            RolSistema response = new ();
            if (CheckUserRole is null)
            {
                response = await AddToDatabase(new RolSistema() { Nombre = Helpers.Constants.User });
                await AddToDatabase(new RolUsuario() { IdRol= response.Id, IdUsuario = applicationUser.Id });
            }
            else
            {
                await AddToDatabase(new RolUsuario() { IdRol=CheckUserRole.Id, IdUsuario = applicationUser.Id });
            }
            return new GeneralResponse(true, "Cuenta creada");
        }

        public async Task<LoginResponse> SignInAsync(Login usuario)
        {
            if (usuario is null) return new LoginResponse(false, "El modelo está vacío");

            var applicationUser = await FindUserByEmail(usuario.Correo!);
            if (applicationUser is null) return new LoginResponse(false, "Usuario no encontrado");

            //Verificar contrasena
            if (!BCrypt.Net.BCrypt.Verify(usuario.Contrasena, applicationUser.Contrasena))
                return new LoginResponse(false, "Correo o contrasena inválida");

            var getUserRole = await FindUserRole(applicationUser.Id);
            if (getUserRole is null) return new LoginResponse(false, "Rol de usuario no encontrado");

            var getRoleName = await FindRoleName(getUserRole.Id);
            if (getUserRole is null) return new LoginResponse(false, "Rol de usuario no encontrado");

            string jwtToken = GenerateToken(applicationUser, getRoleName!.Nombre!);
            string refreshToken = GenerateRefreshToken();

            //Guardar el token recargado en la base de datos
            var findUser = await appDbContext.RecargarInfoTokens.FirstOrDefaultAsync(_ => _.IdUsuario == applicationUser.Id);
            if(findUser is not null)
            {
                findUser!.Token = refreshToken;
                await appDbContext.SaveChangesAsync();
            }
            else
            {
                await AddToDatabase(new InfoRecargarToken() { Token = refreshToken, IdUsuario = applicationUser.Id });
            }

            return new LoginResponse(true, "Inicio de sesión exitoso", jwtToken, refreshToken);
        }

        private string GenerateToken(UsuarioApp usuario, string rol)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Value.Key!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre!),
                new Claim(ClaimTypes.Email, usuario.Correo!),
                new Claim(ClaimTypes.Role, rol!)
            };
            var token = new JwtSecurityToken(
                issuer: config.Value.Issuer,
                audience: config.Value.Audience,
                claims: userClaims,
                expires: DateTime.Now.AddSeconds(2),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<RolUsuario> FindUserRole(int userId) => await appDbContext.RolUsuarios.FirstOrDefaultAsync(_ => _.IdUsuario == userId);

        private async Task<RolSistema> FindRoleName(int roleId) => await appDbContext.RolSistemas.FirstOrDefaultAsync(_ => _.Id == roleId);

        private static string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        private async Task<UsuarioApp> FindUserByEmail(string email) =>
            await appDbContext.Usuarios.FirstOrDefaultAsync(_ => _.Correo.ToLower()!.Equals(email!.ToLower()));

        private async Task<T> AddToDatabase<T>(T model)
        {
            var result = appDbContext.Add(model!);
            await appDbContext.SaveChangesAsync();
            return (T)result.Entity;
        }

        public async Task<LoginResponse> RefreshTokenAsync(RecargarToken token)
        {
            if (token is null) return new LoginResponse(false, "El modelo está vacío");

            var findToken = await appDbContext.RecargarInfoTokens.FirstOrDefaultAsync(_ => _.Token!.Equals(token.Token));
            if (findToken is null) return new LoginResponse(false, "Se necesita recargar el token");

            //Obtener detalles de usuario
            var user = await appDbContext.Usuarios.FirstOrDefaultAsync(_ => _.Id == findToken.IdUsuario);
            if (user is null) return new LoginResponse(false, "No se pudo generar un token debido a que el usuario no se encontró");

            var userRole = await FindUserRole(user.Id);
            var roleName = await FindRoleName(userRole.IdRol);
            string jwtToken = GenerateToken(user, roleName.Nombre!);
            string refreshToken = GenerateRefreshToken();

            var updateRefreshToken = await appDbContext.RecargarInfoTokens.FirstOrDefaultAsync(_ => _.IdUsuario == user.Id);
            if (updateRefreshToken is null) return new LoginResponse(false, "No se pudo recargar el token debido a que el usuario no ha iniciaso sesión");

            updateRefreshToken.Token = refreshToken;
            await appDbContext.SaveChangesAsync();
            return new LoginResponse(true, "Token recargado exitosamente", jwtToken, refreshToken);
        }
    }
}
