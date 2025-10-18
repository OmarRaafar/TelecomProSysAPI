using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public interface IAuthService
    {
        string GenerateToken(ApplicationUser user);
        string GenerateRefreshToken();
        Task<string?> RefreshAccessTokenAsync(string refreshToken);



    }
}
