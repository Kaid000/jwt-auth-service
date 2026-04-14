using Application.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(
            string email,
            string password,
            string? ip,
            string? userAgent);

        Task<AuthResponse> Refresh(string refreshToken);
    }
}
