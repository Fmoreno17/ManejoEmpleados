using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Responses
{
    public record LoginResponse(bool Flag, string Mensaje = null!, string Token = null!, string RefreshToken = null!);
}
