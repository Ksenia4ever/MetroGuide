using MetroGuide.Application.DTOs;

namespace MetroGuide.Application.Interfaces
{
    public interface IAttractionService
    {
        Task<List<AttractionDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<AttractionDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<StationAttractionDto>> GetByStationIdAsync(
            int stationId,
            CancellationToken cancellationToken = default);

        Task<List<AttractionDto>> SearchAsync(
            string name,
            CancellationToken cancellationToken = default);
    }
}