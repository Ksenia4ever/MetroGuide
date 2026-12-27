using MetroGuide.Application.DTOs;

namespace MetroGuide.Application.Interfaces
{
    public interface IMetroLineService
    {
        Task<List<MetroLineDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<List<MetroStationDto>> SearchStationsAsync(
            string name,
            CancellationToken cancellationToken = default);
    }
}