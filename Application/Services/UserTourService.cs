using MetroGuide.Application.DTOs.UserTours;
using MetroGuide.Application.Exceptions;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Constants;
using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Services
{
    public class UserTourService : IUserTourService
    {
        private readonly IUserTourRepository _repository;

        public UserTourService(IUserTourRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<UserTourDto>> GetByAccountIdAsync(
            int accountId)
        {
            var userTours =
                await _repository.GetByAccountIdAsync(accountId);

            return userTours.Select(MapToDto).ToList();
        }

        public async Task<UserTourDto?> GetByIdAsync(
            int accountId,
            int userTourId)
        {
            var userTour = await _repository.GetByIdAsync(
                accountId, userTourId);

            return userTour == null
                ? null
                : MapToDto(userTour);
        }

        public async Task<UserTourDto?> StartAsync(
            int accountId,
            StartUserTourRequest request)
        {
            var activeTour = await _repository.GetActiveAsync(
                accountId, request.TourId);

            if (activeTour != null)
            {
                return MapToDto(activeTour);
            }

            var tour = await _repository.GetTourWithStopsAsync(
                request.TourId);

            if (tour == null)
            {
                return null;
            }

            var firstStop = GetOrderedStops(tour)
                .FirstOrDefault();

            if (firstStop == null)
            {
                throw new UserTourStateException(
                    "This tour has no stops.");
            }

            var userTour = new UserTour
            {
                AccountId = accountId,
                TourId = tour.Id,
                StartedAt = DateTime.UtcNow,
                CurrentTourStopId = firstStop.Id,
                Status = UserTourStatuses.InProgress
            };

            var added = await _repository.TryAddAsync(userTour);

            if (!added)
            {
                activeTour = await _repository.GetActiveAsync(
                    accountId, request.TourId);

                if (activeTour == null)
                {
                    throw new UserTourStateException(
                        "Tour progress has changed. Please try again.");
                }

                return MapToDto(activeTour);
            }

            return await GetByIdAsync(accountId, userTour.Id);
        }

        public async Task<UserTourDto?> UpdateProgressAsync(
            int accountId,
            int userTourId,
            UpdateUserTourProgressRequest request)
        {
            var userTour = await _repository.GetByIdAsync(
                accountId, userTourId);

            if (userTour == null)
            {
                return null;
            }

            EnsureInProgress(userTour);

            var stops = GetOrderedStops(userTour.Tour);

            var currentIndex = stops.FindIndex(s =>
                s.Id == userTour.CurrentTourStopId);

            if (currentIndex < 0)
            {
                throw new UserTourStateException(
                    "Current tour stop is unavailable.");
            }

            // Repeated request for the same stop.
            if (userTour.CurrentTourStopId == request.TourStopId)
            {
                return MapToDto(userTour);
            }

            if (currentIndex + 1 >= stops.Count)
            {
                throw new UserTourStateException(
                    "You have reached the last stop.");
            }

            var nextStop = stops[currentIndex + 1];

            if (nextStop.Id != request.TourStopId)
            {
                throw new UserTourStateException(
                    "You must visit tour stops in order.");
            }

            var updated =
                await _repository.TryUpdateProgressAsync(
                    accountId,
                    userTourId,
                    stops[currentIndex].Id,
                    nextStop.Id);

            var latest = await _repository.GetByIdAsync(
                accountId, userTourId);

            if (latest == null)
            {
                return null;
            }

            if (!updated &&
                (latest.Status != UserTourStatuses.InProgress ||
                 latest.CurrentTourStopId != request.TourStopId))
            {
                throw new UserTourStateException(
                    "Tour progress has changed. Please try again.");
            }

            return MapToDto(latest);
        }

        public async Task<UserTourDto?> CompleteAsync(
            int accountId,
            int userTourId)
        {
            var userTour = await _repository.GetByIdAsync(
                accountId, userTourId);

            if (userTour == null)
            {
                return null;
            }

            if (userTour.Status == UserTourStatuses.Completed)
            {
                return MapToDto(userTour);
            }

            EnsureInProgress(userTour);

            var lastStop = GetOrderedStops(userTour.Tour)
                .LastOrDefault();

            if (lastStop == null ||
                userTour.CurrentTourStopId != lastStop.Id)
            {
                throw new UserTourStateException(
                    "You must reach the last stop before completing the tour.");
            }

            var completed = await _repository.TryCompleteAsync(
                accountId,
                userTourId,
                lastStop.Id,
                DateTime.UtcNow);

            var latest = await _repository.GetByIdAsync(
                accountId, userTourId);

            if (latest == null)
            {
                return null;
            }

            if (!completed &&
                latest.Status != UserTourStatuses.Completed)
            {
                throw new UserTourStateException(
                    "Tour progress has changed. Please try again.");
            }

            return MapToDto(latest);
        }

        private static List<TourStop> GetOrderedStops(Tour tour)
        {
            return tour.TourStops
                .OrderBy(s => s.StopOrder)
                .ThenBy(s => s.Id)
                .ToList();
        }

        private static void EnsureInProgress(UserTour userTour)
        {
            if (userTour.Status != UserTourStatuses.InProgress)
            {
                throw new UserTourStateException(
                    "This tour is not in progress.");
            }
        }

        private static UserTourDto MapToDto(UserTour userTour)
        {
            var stops = GetOrderedStops(userTour.Tour);

            var currentIndex = stops.FindIndex(s =>
                s.Id == userTour.CurrentTourStopId);

            int? nextStopId = null;

            if (userTour.Status == UserTourStatuses.InProgress &&
                currentIndex >= 0 &&
                currentIndex + 1 < stops.Count)
            {
                nextStopId = stops[currentIndex + 1].Id;
            }

            return new UserTourDto
            {
                Id = userTour.Id,
                TourId = userTour.TourId,
                TourTitle = userTour.Tour.Title,
                StartedAt = userTour.StartedAt,
                CompletedAt = userTour.CompletedAt,
                Status = userTour.Status,
                CurrentTourStopId = userTour.CurrentTourStopId,
                CurrentStopNumber = currentIndex >= 0
                    ? currentIndex + 1
                    : null,
                NextTourStopId = nextStopId,
                TotalStops = stops.Count
            };
        }
    }
}