using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Services
{
    public class MetroLineService : IMetroLineService
    {
        private readonly IMetroLineRepository _metroLineRepository;

        public MetroLineService(
            IMetroLineRepository metroLineRepository)
        {
            _metroLineRepository = metroLineRepository;
        }

        public async Task<List<MetroLineDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var metroLines =
                await _metroLineRepository
                    .GetAllWithStationsAsync(cancellationToken);

            return metroLines
                .Select(line => new MetroLineDto
                {
                    Id = line.Id,
                    Name = line.Name,
                    Color = line.Color,
                    DisplayOrder = line.DisplayOrder,

                    Stations = line.Stations
                        .OrderBy(station => station.Id)
                        .Select(MapStation)
                        .ToList()
                })
                .ToList();
        }

        public async Task<List<MetroStationDto>> SearchStationsAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<MetroStationDto>();
            }

            var stations =
                await _metroLineRepository.SearchStationsAsync(
                    name.Trim(),
                    cancellationToken);

            return stations
                .Select(MapStation)
                .ToList();
        }

        private static MetroStationDto MapStation(
            MetroStation station)
        {
            return new MetroStationDto
            {
                Id = station.Id,
                Name = station.Name,
                MapX = station.MapX,
                MapY = station.MapY
            };
        }
    }
}