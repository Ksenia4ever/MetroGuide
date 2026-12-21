using MetroGuide.Application.DTOs;

namespace MetroGuide.Application.Interfaces
{
    public interface IMetroLineService
    {
        Task<List<MetroLineDto>> GetAllAsync(
            CancellationToken cancellationToken = default);
    }
}