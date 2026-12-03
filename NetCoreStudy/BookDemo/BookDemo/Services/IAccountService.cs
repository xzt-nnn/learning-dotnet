using BookDemo.Models.DTO;
using BookDemo.Models.VO;

namespace BookDemo.Services
{
    public interface IAccountService
    {
        Task<RegisterResultVO> RegisterAsync(RegisterDTO registerDTO);
    }
}
