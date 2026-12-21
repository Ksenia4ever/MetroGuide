using MetroGuide.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(MetroGuideDbContext context)
        {
            await SeedMetroAsync(context);
            await SeedAttractionsAsync(context);
            await SeedTourThemesAsync(context);
        }

        private static async Task SeedMetroAsync(MetroGuideDbContext context)
        {
            if (await context.MetroLines.AnyAsync())
            {
                return;
            }

            var redLine = new MetroLine
            {
                Name = "Святошинсько-Броварська",
                Color = "#E31E24",
                DisplayOrder = 1
            };

            var blueLine = new MetroLine
            {
                Name = "Оболонсько-Теремківська",
                Color = "#0078BF",
                DisplayOrder = 2
            };

            var greenLine = new MetroLine
            {
                Name = "Сирецько-Печерська",
                Color = "#00A650",
                DisplayOrder = 3
            };

            context.MetroLines.AddRange(redLine, blueLine, greenLine);
            await context.SaveChangesAsync();

            var stations = new List<MetroStation>
            {
                // RED LINE
                new() { Name = "Академмістечко", MetroLineId = redLine.Id, MapX = 80, MapY = 420 },
                new() { Name = "Житомирська", MetroLineId = redLine.Id, MapX = 120, MapY = 420 },
                new() { Name = "Святошин", MetroLineId = redLine.Id, MapX = 160, MapY = 420 },
                new() { Name = "Нивки", MetroLineId = redLine.Id, MapX = 200, MapY = 420 },
                new() { Name = "Берестейська", MetroLineId = redLine.Id, MapX = 240, MapY = 420 },
                new() { Name = "Шулявська", MetroLineId = redLine.Id, MapX = 280, MapY = 420 },
                new() { Name = "Політехнічний інститут", MetroLineId = redLine.Id, MapX = 320, MapY = 420 },
                new() { Name = "Вокзальна", MetroLineId = redLine.Id, MapX = 360, MapY = 420 },
                new() { Name = "Університет", MetroLineId = redLine.Id, MapX = 400, MapY = 420 },
                new() { Name = "Театральна", MetroLineId = redLine.Id, MapX = 440, MapY = 420 },
                new() { Name = "Хрещатик", MetroLineId = redLine.Id, MapX = 480, MapY = 420 },
                new() { Name = "Арсенальна", MetroLineId = redLine.Id, MapX = 530, MapY = 420 },
                new() { Name = "Дніпро", MetroLineId = redLine.Id, MapX = 580, MapY = 420 },
                new() { Name = "Гідропарк", MetroLineId = redLine.Id, MapX = 630, MapY = 420 },
                new() { Name = "Лівобережна", MetroLineId = redLine.Id, MapX = 680, MapY = 420 },
                new() { Name = "Дарниця", MetroLineId = redLine.Id, MapX = 730, MapY = 420 },
                new() { Name = "Чернігівська", MetroLineId = redLine.Id, MapX = 780, MapY = 420 },
                new() { Name = "Лісова", MetroLineId = redLine.Id, MapX = 830, MapY = 420 },

                // BLUE LINE
                new() { Name = "Героїв Дніпра", MetroLineId = blueLine.Id, MapX = 480, MapY = 80 },
                new() { Name = "Мінська", MetroLineId = blueLine.Id, MapX = 480, MapY = 120 },
                new() { Name = "Оболонь", MetroLineId = blueLine.Id, MapX = 480, MapY = 160 },
                new() { Name = "Почайна", MetroLineId = blueLine.Id, MapX = 480, MapY = 200 },
                new() { Name = "Тараса Шевченка", MetroLineId = blueLine.Id, MapX = 480, MapY = 240 },
                new() { Name = "Контрактова площа", MetroLineId = blueLine.Id, MapX = 480, MapY = 280 },
                new() { Name = "Поштова площа", MetroLineId = blueLine.Id, MapX = 480, MapY = 320 },
                new() { Name = "Майдан Незалежності", MetroLineId = blueLine.Id, MapX = 480, MapY = 370 },
                new() { Name = "Площа Українських Героїв", MetroLineId = blueLine.Id, MapX = 480, MapY = 470 },
                new() { Name = "Олімпійська", MetroLineId = blueLine.Id, MapX = 480, MapY = 510 },
                new() { Name = "Палац Україна", MetroLineId = blueLine.Id, MapX = 480, MapY = 550 },
                new() { Name = "Либідська", MetroLineId = blueLine.Id, MapX = 480, MapY = 590 },
                new() { Name = "Деміївська", MetroLineId = blueLine.Id, MapX = 480, MapY = 630 },
                new() { Name = "Голосіївська", MetroLineId = blueLine.Id, MapX = 480, MapY = 670 },
                new() { Name = "Васильківська", MetroLineId = blueLine.Id, MapX = 480, MapY = 710 },
                new() { Name = "Виставковий центр", MetroLineId = blueLine.Id, MapX = 480, MapY = 750 },
                new() { Name = "Іподром", MetroLineId = blueLine.Id, MapX = 480, MapY = 790 },
                new() { Name = "Теремки", MetroLineId = blueLine.Id, MapX = 480, MapY = 830 },

                // GREEN LINE
                new() { Name = "Сирець", MetroLineId = greenLine.Id, MapX = 250, MapY = 150 },
                new() { Name = "Дорогожичі", MetroLineId = greenLine.Id, MapX = 290, MapY = 190 },
                new() { Name = "Лук'янівська", MetroLineId = greenLine.Id, MapX = 330, MapY = 230 },
                new() { Name = "Золоті ворота", MetroLineId = greenLine.Id, MapX = 420, MapY = 370 },
                new() { Name = "Палац спорту", MetroLineId = greenLine.Id, MapX = 520, MapY = 470 },
                new() { Name = "Кловська", MetroLineId = greenLine.Id, MapX = 560, MapY = 510 },
                new() { Name = "Печерська", MetroLineId = greenLine.Id, MapX = 600, MapY = 550 },
                new() { Name = "Звіринецька", MetroLineId = greenLine.Id, MapX = 640, MapY = 590 },
                new() { Name = "Видубичі", MetroLineId = greenLine.Id, MapX = 680, MapY = 630 },
                new() { Name = "Славутич", MetroLineId = greenLine.Id, MapX = 720, MapY = 670 },
                new() { Name = "Осокорки", MetroLineId = greenLine.Id, MapX = 760, MapY = 710 },
                new() { Name = "Позняки", MetroLineId = greenLine.Id, MapX = 800, MapY = 750 },
                new() { Name = "Харківська", MetroLineId = greenLine.Id, MapX = 840, MapY = 790 },
                new() { Name = "Вирлиця", MetroLineId = greenLine.Id, MapX = 880, MapY = 830 },
                new() { Name = "Бориспільська", MetroLineId = greenLine.Id, MapX = 920, MapY = 870 },
                new() { Name = "Червоний хутір", MetroLineId = greenLine.Id, MapX = 960, MapY = 910 }
            };

            context.MetroStations.AddRange(stations);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAttractionsAsync(MetroGuideDbContext context)
        {
            if (await context.Attractions.AnyAsync())
            {
                return;
            }

            var goldenGateStation = await context.MetroStations
                .FirstAsync(x => x.Name == "Золоті ворота");

            var maidanStation = await context.MetroStations
                .FirstAsync(x => x.Name == "Майдан Незалежності");

            var arsenalnaStation = await context.MetroStations
                .FirstAsync(x => x.Name == "Арсенальна");

            var sophia = new Attraction
            {
                Name = "Софійський собор",
                Description =
                    "Одна з найвідоміших історичних пам'яток Києва та частина Національного заповідника «Софія Київська».",
                TextGuide =
                    "Софійський собор є однією з ключових пам'яток історичного центру Києва.",
                Latitude = 50.4528,
                Longitude = 30.5144
            };

            var goldenGate = new Attraction
            {
                Name = "Золоті ворота",
                Description =
                    "Історична пам'ятка оборонної архітектури Київської Русі.",
                TextGuide =
                    "Золоті ворота слугували одним із головних в'їздів до стародавнього Києва.",
                Latitude = 50.4489,
                Longitude = 30.5133
            };

            var maidan = new Attraction
            {
                Name = "Майдан Незалежності",
                Description =
                    "Головна центральна площа Києва та одна з найвідоміших міських локацій.",
                TextGuide =
                    "Майдан Незалежності розташований у самому центрі столиці поруч із Хрещатиком.",
                Latitude = 50.4500,
                Longitude = 30.52417
            };

            var lavra = new Attraction
            {
                Name = "Києво-Печерська лавра",
                Description =
                    "Історико-культурний комплекс та одна з найвідоміших пам'яток Києва.",
                TextGuide =
                    "Києво-Печерська лавра є великим архітектурним і культурним комплексом на Печерську.",
                Latitude = 50.43417,
                Longitude = 30.55917
            };

            context.Attractions.AddRange(
                sophia,
                goldenGate,
                maidan,
                lavra);

            await context.SaveChangesAsync();

            var stationAttractions = new List<StationAttraction>
            {
                new()
                {
                    MetroStationId = goldenGateStation.Id,
                    AttractionId = goldenGate.Id,
                    DistanceMeters = 100,
                    WalkingMinutes = 2
                },
                new()
                {
                    MetroStationId = goldenGateStation.Id,
                    AttractionId = sophia.Id,
                    DistanceMeters = 650,
                    WalkingMinutes = 9
                },
                new()
                {
                    MetroStationId = maidanStation.Id,
                    AttractionId = maidan.Id,
                    DistanceMeters = 100,
                    WalkingMinutes = 2
                },
                new()
                {
                    MetroStationId = arsenalnaStation.Id,
                    AttractionId = lavra.Id,
                    DistanceMeters = 1500,
                    WalkingMinutes = 20
                }
            };

            context.StationAttractions.AddRange(stationAttractions);

            await context.SaveChangesAsync();
        }

        private static async Task SeedTourThemesAsync(
            MetroGuideDbContext context)
        {
            if (await context.TourThemes.AnyAsync())
            {
                return;
            }

            var themes = new List<TourTheme>
            {
                new() { Name = "Історія" },
                new() { Name = "Архітектура" },
                new() { Name = "Мистецтво" },
                new() { Name = "Природа" },
                new() { Name = "Сучасний Київ" }
            };

            context.TourThemes.AddRange(themes);

            await context.SaveChangesAsync();
        }
    }
}