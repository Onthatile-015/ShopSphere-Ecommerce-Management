using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;

namespace ShopSphere.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }
}
