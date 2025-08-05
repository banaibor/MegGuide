using MegGuide.Shared.Models;
using System.Text.Json;

namespace MegGuide.Shared.Services
{
    public interface IDataService
    {
        Task<List<Guide>> GetGuidesAsync();
        Task<List<Experience>> GetExperiencesAsync();
        Task<List<Village>> GetVillagesAsync();
        Task<List<RoadTrip>> GetRoadTripsAsync();
        Task<List<Booking>> GetBookingsAsync(int userId);
        Task<List<Alert>> GetActiveAlertsAsync();
        Task<UserProfile> GetUserProfileAsync(int userId);
        Task<List<Subscription>> GetSubscriptionPlansAsync();
        Task<List<LiveUpdate>> GetLiveUpdatesAsync(Location userLocation);
        Task<WeatherInfo> GetWeatherInfoAsync(Location location);
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<bool> UpdateUserProfileAsync(UserProfile profile);
    }

    public class DataService : IDataService
    {
        private readonly HttpClient _httpClient;

        public DataService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Guide>> GetGuidesAsync()
        {
            await Task.Delay(500); // Simulate API call
            return GetDummyGuides();
        }

        public async Task<List<Experience>> GetExperiencesAsync()
        {
            await Task.Delay(500);
            return GetDummyExperiences();
        }

        public async Task<List<Village>> GetVillagesAsync()
        {
            await Task.Delay(500);
            return GetDummyVillages();
        }

        public async Task<List<RoadTrip>> GetRoadTripsAsync()
        {
            await Task.Delay(500);
            return GetDummyRoadTrips();
        }

        public async Task<List<Booking>> GetBookingsAsync(int userId)
        {
            await Task.Delay(500);
            return GetDummyBookings();
        }

        public async Task<List<Alert>> GetActiveAlertsAsync()
        {
            await Task.Delay(300);
            return GetDummyAlerts();
        }

        public async Task<UserProfile> GetUserProfileAsync(int userId)
        {
            await Task.Delay(300);
            return GetDummyUserProfile();
        }

        public async Task<List<Subscription>> GetSubscriptionPlansAsync()
        {
            await Task.Delay(300);
            return GetDummySubscriptions();
        }

        public async Task<List<LiveUpdate>> GetLiveUpdatesAsync(Location userLocation)
        {
            await Task.Delay(400);
            return GetDummyLiveUpdates();
        }

        public async Task<WeatherInfo> GetWeatherInfoAsync(Location location)
        {
            await Task.Delay(300);
            return GetDummyWeather();
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            await Task.Delay(500);
            booking.Id = Random.Shared.Next(1000, 9999);
            booking.Status = "Pending";
            booking.BookingDate = DateTime.Now;
            return booking;
        }

        public async Task<bool> UpdateUserProfileAsync(UserProfile profile)
        {
            await Task.Delay(300);
            return true;
        }

        // Dummy data methods
        private List<Guide> GetDummyGuides()
        {
            return new List<Guide>
            {
                new Guide
                {
                    Id = 1,
                    Name = "Khyrmen Syiemlieh",
                    Bio = "Born and raised in the heart of Meghalaya, I have been guiding travelers for over 8 years. My passion lies in showcasing the hidden gems of Khasi culture and the natural wonders of our beautiful state.",
                    Region = "East Khasi Hills",
                    Languages = new List<string> { "English", "Khasi", "Hindi" },
                    Specialties = new List<string> { "Trekking", "Cultural Tours", "Photography", "Living Root Bridges" },
                    HourlyRate = 500,
                    DailyRate = 3500,
                    Rating = 4.9,
                    ReviewCount = 156,
                    ProfileImage = "guides/khyrmen-syiemlieh.jpg",
                    LicenseNumber = "ML-GUIDE-2016-001",
                    IsVerified = true,
                    IsAvailable = true,
                    Location = new Location { Latitude = 25.5788, Longitude = 91.8933, Address = "Shillong, Meghalaya", District = "East Khasi Hills" },
                    Photos = new List<string> { "guides/khyrmen-action-1.jpg", "guides/khyrmen-action-2.jpg", "guides/khyrmen-group.jpg" },
                    ContactPhone = "+91-98765-43210",
                    AvailableDates = new List<DateTime> { DateTime.Today.AddDays(1), DateTime.Today.AddDays(2), DateTime.Today.AddDays(5) },
                    CertificationBody = "Meghalaya Tourism Board"
                },
                new Guide
                {
                    Id = 2,
                    Name = "Banteilang Majaw",
                    Bio = "With a background in environmental science and 6 years of guiding experience, I specialize in eco-tourism and bird watching. I love sharing stories about our rich biodiversity and conservation efforts.",
                    Region = "West Khasi Hills",
                    Languages = new List<string> { "English", "Khasi", "Garo" },
                    Specialties = new List<string> { "Bird Watching", "Eco-Tourism", "Village Stays", "Traditional Cuisine" },
                    HourlyRate = 450,
                    DailyRate = 3200,
                    Rating = 4.8,
                    ReviewCount = 89,
                    ProfileImage = "guides/banteilang-majaw.jpg",
                    LicenseNumber = "ML-GUIDE-2018-045",
                    IsVerified = true,
                    IsAvailable = true,
                    Location = new Location { Latitude = 25.4670, Longitude = 91.1809, Address = "Nongstoin, Meghalaya", District = "West Khasi Hills" },
                    Photos = new List<string> { "guides/banteilang-birds.jpg", "guides/banteilang-village.jpg", "guides/banteilang-cooking.jpg" },
                    ContactPhone = "+91-87654-32109",
                    AvailableDates = new List<DateTime> { DateTime.Today.AddDays(3), DateTime.Today.AddDays(4), DateTime.Today.AddDays(7) },
                    CertificationBody = "Meghalaya Tourism Board"
                },
                new Guide
                {
                    Id = 3,
                    Name = "Donkupar Kharkongor",
                    Bio = "Adventure is my middle name! As a certified rock climbing instructor and caving expert, I lead thrilling expeditions to Meghalaya's most challenging terrains. Safety and fun are my top priorities.",
                    Region = "Jaintia Hills",
                    Languages = new List<string> { "English", "Pnar", "Hindi" },
                    Specialties = new List<string> { "Adventure Sports", "Caving", "Rock Climbing", "River Rafting" },
                    HourlyRate = 600,
                    DailyRate = 4000,
                    Rating = 4.9,
                    ReviewCount = 234,
                    ProfileImage = "guides/donkupar-kharkongor.jpg",
                    LicenseNumber = "ML-GUIDE-2015-012",
                    IsVerified = true,
                    IsAvailable = false,
                    Location = new Location { Latitude = 25.4304, Longitude = 92.2103, Address = "Jowai, Meghalaya", District = "West Jaintia Hills" },
                    Photos = new List<string> { "guides/donkupar-climbing.jpg", "guides/donkupar-cave.jpg", "guides/donkupar-group-adventure.jpg" },
                    ContactPhone = "+91-76543-21098",
                    AvailableDates = new List<DateTime> { DateTime.Today.AddDays(10), DateTime.Today.AddDays(12) },
                    CertificationBody = "Adventure Tourism Association of Meghalaya"
                },
                new Guide
                {
                    Id = 4,
                    Name = "Wansuk Rynjah",
                    Bio = "Photography and storytelling are my passions. I help travelers capture the perfect shots while sharing fascinating stories about our folklore, traditions, and the legends behind every landmark.",
                    Region = "South West Khasi Hills",
                    Languages = new List<string> { "English", "Khasi", "Bengali" },
                    Specialties = new List<string> { "Photography Tours", "Folklore & Stories", "Sunrise/Sunset Points", "Cultural Heritage" },
                    HourlyRate = 480,
                    DailyRate = 3300,
                    Rating = 4.7,
                    ReviewCount = 112,
                    ProfileImage = "guides/wansuk-rynjah.jpg",
                    LicenseNumber = "ML-GUIDE-2019-078",
                    IsVerified = true,
                    IsAvailable = true,
                    Location = new Location { Latitude = 25.3070, Longitude = 90.9728, Address = "Mawkyrwat, Meghalaya", District = "South West Khasi Hills" },
                    Photos = new List<string> { "guides/wansuk-camera.jpg", "guides/wansuk-sunset.jpg", "guides/wansuk-teaching.jpg" },
                    ContactPhone = "+91-65432-10987",
                    AvailableDates = new List<DateTime> { DateTime.Today.AddDays(1), DateTime.Today.AddDays(3), DateTime.Today.AddDays(6) },
                    CertificationBody = "Meghalaya Tourism Board"
                },
                new Guide
                {
                    Id = 5,
                    Name = "Phiralang Dkhar",
                    Bio = "Born in Garo Hills, I am passionate about showcasing the unique Garo culture and traditions. I specialize in multi-day village experiences and traditional music & dance workshops.",
                    Region = "Garo Hills",
                    Languages = new List<string> { "English", "Garo", "Hindi", "Assamese" },
                    Specialties = new List<string> { "Garo Culture", "Traditional Music", "Village Homestays", "Handicrafts" },
                    HourlyRate = 420,
                    DailyRate = 2800,
                    Rating = 4.6,
                    ReviewCount = 78,
                    ProfileImage = "guides/phiralang-dkhar.jpg",
                    LicenseNumber = "ML-GUIDE-2020-156",
                    IsVerified = true,
                    IsAvailable = true,
                    Location = new Location { Latitude = 25.5937, Longitude = 90.2213, Address = "Tura, Meghalaya", District = "West Garo Hills" },
                    Photos = new List<string> { "guides/phiralang-music.jpg", "guides/phiralang-village.jpg", "guides/phiralang-crafts.jpg" },
                    ContactPhone = "+91-54321-09876",
                    AvailableDates = new List<DateTime> { DateTime.Today.AddDays(2), DateTime.Today.AddDays(5), DateTime.Today.AddDays(8) },
                    CertificationBody = "Meghalaya Tourism Board"
                }
            };
        }

        private List<Experience> GetDummyExperiences()
        {
            return new List<Experience>
            {
                new Experience
                {
                    Id = 1,
                    Title = "Living Root Bridge Trek",
                    Description = "Experience the iconic double-decker living root bridge in Nongriat village. This marvel of Khasi bio-engineering is over 100 years old.",
                    Category = "Adventure",
                    Duration = TimeSpan.FromHours(8),
                    Price = 2500,
                    Location = new Location { Latitude = 25.2579, Longitude = 91.6958, Address = "Nongriat Village, Meghalaya", District = "East Khasi Hills" },
                    Images = new List<string> { "experiences/living-root-bridge.jpg", "experiences/living-root-bridge-2.jpg", "experiences/living-root-bridge-trek.jpg" },
                    GuideId = 1,
                    Rating = 4.9,
                    ReviewCount = 156,
                    DifficultyLevel = "Moderate",
                    Includes = new List<string> { "Professional Guide", "Safety Equipment", "Photography Assistance", "Local Snacks" },
                    Requirements = new List<string> { "Good Physical Fitness", "Trekking Shoes", "Water Bottle", "Camera" },
                    BestSeason = "October to March",
                    MaxGroupSize = 8
                },
                new Experience
                {
                    Id = 2,
                    Title = "Mawlynnong Cultural Tour",
                    Description = "Visit Asia's cleanest village and experience traditional Khasi culture. Meet locals, learn about their customs, and enjoy organic cuisine.",
                    Category = "Cultural",
                    Duration = TimeSpan.FromHours(6),
                    Price = 1800,
                    Location = new Location { Latitude = 25.1924, Longitude = 91.8739, Address = "Mawlynnong Village, Meghalaya", District = "East Khasi Hills" },
                    Images = new List<string> { "villages/mawlynnong-village.jpg", "villages/mawlynnong-clean.jpg", "villages/mawlynnong-culture.jpg" },
                    GuideId = 2,
                    Rating = 4.8,
                    ReviewCount = 203,
                    DifficultyLevel = "Easy",
                    Includes = new List<string> { "Village Tour", "Traditional Lunch", "Cultural Performance", "Craft Workshop" },
                    Requirements = new List<string> { "Comfortable Walking Shoes", "Respectful Clothing", "Open Mind" },
                    BestSeason = "Year Round",
                    MaxGroupSize = 12
                },
                new Experience
                {
                    Id = 3,
                    Title = "Cherrapunji Waterfall Safari",
                    Description = "Explore the wettest place on Earth with visits to multiple waterfalls including Nohkalikai, Seven Sisters, and Rainbow Falls.",
                    Category = "Nature",
                    Duration = TimeSpan.FromHours(10),
                    Price = 3200,
                    Location = new Location { Latitude = 25.2948, Longitude = 91.7320, Address = "Cherrapunji, Meghalaya", District = "East Khasi Hills" },
                    Images = new List<string> { "experiences/cherrapunji-waterfalls.jpg", "experiences/nohkalikai-falls.jpg", "experiences/seven-sisters-falls.jpg" },
                    GuideId = 3,
                    Rating = 4.7,
                    ReviewCount = 89,
                    DifficultyLevel = "Easy",
                    Includes = new List<string> { "Transportation", "Entry Fees", "Professional Guide", "Lunch" },
                    Requirements = new List<string> { "Rain Gear", "Camera", "Comfortable Shoes" },
                    BestSeason = "June to September",
                    MaxGroupSize = 15
                },
                new Experience
                {
                    Id = 4,
                    Title = "Dawki Crystal River Boating",
                    Description = "Experience the crystal clear waters of Umngot River in Dawki. The water is so clear that boats appear to be floating in air!",
                    Category = "Adventure",
                    Duration = TimeSpan.FromHours(5),
                    Price = 2200,
                    Location = new Location { Latitude = 25.0875, Longitude = 92.0118, Address = "Dawki, Meghalaya", District = "West Jaintia Hills" },
                    Images = new List<string> { "experiences/dawki-river.jpg", "experiences/dawki-boat.jpg", "experiences/umngot-clear-water.jpg" },
                    GuideId = 4,
                    Rating = 4.6,
                    ReviewCount = 142,
                    DifficultyLevel = "Easy",
                    Includes = new List<string> { "Boat Ride", "Life Jackets", "Photography", "Snacks" },
                    Requirements = new List<string> { "Swimming Knowledge (Optional)", "Sun Protection", "Change of Clothes" },
                    BestSeason = "November to April",
                    MaxGroupSize = 10
                },
                new Experience
                {
                    Id = 5,
                    Title = "Shillong City Heritage Walk",
                    Description = "Discover the Scotland of the East with visits to historical sites, local markets, and colonial architecture.",
                    Category = "Cultural",
                    Duration = TimeSpan.FromHours(4),
                    Price = 1200,
                    Location = new Location { Latitude = 25.5788, Longitude = 91.8933, Address = "Shillong, Meghalaya", District = "East Khasi Hills" },
                    Images = new List<string> { "experiences/shillong-city.jpg", "experiences/shillong-market.jpg", "experiences/shillong-cathedral.jpg" },
                    GuideId = 5,
                    Rating = 4.4,
                    ReviewCount = 67,
                    DifficultyLevel = "Easy",
                    Includes = new List<string> { "Walking Tour", "Local Guide", "Market Visit", "Traditional Tea" },
                    Requirements = new List<string> { "Comfortable Walking Shoes", "Weather Appropriate Clothing" },
                    BestSeason = "October to March",
                    MaxGroupSize = 20
                }
            };
        }

        private List<Village> GetDummyVillages()
        {
            return new List<Village>
            {
                new Village
                {
                    Id = 1,
                    Name = "Mawlynnong",
                    Description = "Asia's cleanest village known for its eco-friendly practices and traditional Khasi culture.",
                    Location = new Location { Latitude = 25.2632, Longitude = 91.8709, Address = "East Khasi Hills" },
                    Images = new List<string> { "mawlynnong_village1.jpg", "mawlynnong_village2.jpg" },
                    Culture = "Khasi",
                    Attractions = new List<string> { "Balancing Rock", "Living Root Bridge", "Tree Houses", "Clean Streets" },
                    ContactPerson = "Village Headman - Mr. Rishot Kharkongor",
                    ContactPhone = "+91-9876543220",
                    HasHomestay = true,
                    HasLocalCuisine = true,
                    PopularFestivals = "Shad Suk Mynsiem, Christmas"
                },
                new Village
                {
                    Id = 2,
                    Name = "Kongthong",
                    Description = "The whistling village where each person has a unique tune instead of a name.",
                    Location = new Location { Latitude = 25.3521, Longitude = 91.7749, Address = "East Khasi Hills" },
                    Images = new List<string> { "kongthong1.jpg", "kongthong2.jpg" },
                    Culture = "Khasi",
                    Attractions = new List<string> { "Whistling Tradition", "Scenic Valley Views", "Traditional Handicrafts" },
                    ContactPerson = "Village Secretary - Mrs. Angela Sunn",
                    ContactPhone = "+91-9876543221",
                    HasHomestay = true,
                    HasLocalCuisine = true,
                    PopularFestivals = "Shad Suk Mynsiem, Ka Pomblang Nongkrem"
                }
            };
        }

        private List<RoadTrip> GetDummyRoadTrips()
        {
            return new List<RoadTrip>
            {
                new RoadTrip
                {
                    Id = 1,
                    Title = "Meghalaya Circuit: Clouds to Caves",
                    Description = "A complete 7-day journey covering Shillong, Cherrapunji, Mawlynnong, and the mystical caves of Meghalaya.",
                    Duration = TimeSpan.FromDays(7),
                    TotalDistance = 1200,
                    DifficultyLevel = "Moderate",
                    Images = new List<string> { "circuit1.jpg", "circuit2.jpg" },
                    BestSeason = "October to March",
                    Highlights = new List<string> { "Living Root Bridges", "Cleanest Village", "Wettest Place on Earth", "Crystal Caves" },
                    RoadConditions = "Mostly good, some hilly sections",
                    EstimatedCost = 25000,
                    Stops = new List<RoadTripStop>
                    {
                        new RoadTripStop
                        {
                            Order = 1,
                            Name = "Shillong",
                            Description = "Scotland of the East - Hill station with colonial charm",
                            Location = new Location { Latitude = 25.5788, Longitude = 91.8933 },
                            RecommendedStayTime = TimeSpan.FromDays(2),
                            Activities = new List<string> { "Police Bazaar", "Ward's Lake", "Elephant Falls" },
                            Type = "City",
                            BestTimeToVisit = "Morning to Evening"
                        }
                    }
                }
            };
        }

        private List<Booking> GetDummyBookings()
        {
            return new List<Booking>
            {
                new Booking
                {
                    Id = 1,
                    UserId = 1,
                    GuideId = 1,
                    ExperienceId = 1,
                    BookingDate = DateTime.Now.AddDays(-5),
                    TravelDate = DateTime.Now.AddDays(3),
                    Duration = TimeSpan.FromHours(6),
                    TotalCost = 2500,
                    Status = "Confirmed",
                    GroupSize = 2,
                    ContactPreference = "WhatsApp",
                    SpecialRequests = "Please arrange lunch during the trek"
                }
            };
        }

        private List<Alert> GetDummyAlerts()
        {
            return new List<Alert>
            {
                new Alert
                {
                    Id = 1,
                    Title = "Perfect Weather for Trekking",
                    Message = "Clear skies and mild temperature perfect for root bridge trek today!",
                    Type = "Weather",
                    Location = new Location { Latitude = 25.2993, Longitude = 91.7362 },
                    CreatedAt = DateTime.Now,
                    ExpiresAt = DateTime.Now.AddHours(6),
                    Priority = "Medium",
                    Category = "Weather",
                    IsActive = true,
                    ActionUrl = "/experiences/1"
                }
            };
        }

        private UserProfile GetDummyUserProfile()
        {
            return new UserProfile
            {
                Id = 1,
                Name = "John Traveler",
                Email = "john@example.com",
                Phone = "+91-9876543200",
                ProfileImage = "user1.jpg",
                Interests = new List<string> { "Adventure", "Culture", "Photography", "Local Cuisine" },
                TravelStyle = "Solo Explorer",
                PreferredLanguages = new List<string> { "English", "Hindi" },
                CurrentLocation = new Location { Latitude = 25.5788, Longitude = 91.8933, Address = "Shillong" },
                SubscriptionTier = "Plus",
                SubscriptionExpiry = DateTime.Now.AddMonths(6),
                IdCardType = "Passport",
                IdCardNumber = "A1234567"
            };
        }

        private List<Subscription> GetDummySubscriptions()
        {
            return new List<Subscription>
            {
                new Subscription
                {
                    Tier = "Free",
                    Name = "Explorer",
                    MonthlyPrice = 0,
                    YearlyPrice = 0,
                    Features = new List<string> { "Basic guide search", "Map location", "Manual browse" },
                    IsPopular = false,
                    Description = "Perfect for occasional travelers"
                },
                new Subscription
                {
                    Tier = "Plus",
                    Name = "Adventurer",
                    MonthlyPrice = 299,
                    YearlyPrice = 2999,
                    Features = new List<string> { "Smart alerts", "Curated routes", "Event notifications", "Priority support" },
                    IsPopular = true,
                    Description = "Best for regular explorers"
                },
                new Subscription
                {
                    Tier = "Pro",
                    Name = "Local Expert",
                    MonthlyPrice = 599,
                    YearlyPrice = 5999,
                    Features = new List<string> { "AI-generated itinerary", "Real-time detours", "Exclusive village events", "No ads", "Personal travel assistant" },
                    IsPopular = false,
                    Description = "Ultimate travel experience"
                }
            };
        }

        private List<LiveUpdate> GetDummyLiveUpdates()
        {
            return new List<LiveUpdate>
            {
                new LiveUpdate
                {
                    Id = 1,
                    Type = "Suggestion",
                    Title = "Secret Waterfall Nearby",
                    Message = "Turn off here for a hidden waterfall - only 15 minutes walk!",
                    Location = new Location { Latitude = 25.3176, Longitude = 91.2999 },
                    Timestamp = DateTime.Now,
                    ActionType = "Navigate",
                    ActionData = "25.3176,91.2999",
                    RequiresSubscription = true,
                    Priority = "High"
                }
            };
        }

        private WeatherInfo GetDummyWeather()
        {
            return new WeatherInfo
            {
                Location = "Shillong, Meghalaya",
                Temperature = 18,
                Condition = "Partly Cloudy",
                Humidity = 75,
                WindSpeed = "10 km/h",
                Visibility = "8 km",
                TravelRecommendation = "Perfect weather for outdoor activities!",
                Forecast = new List<WeatherForecast>
                {
                    new WeatherForecast { Date = DateTime.Now.AddDays(1), HighTemp = 20, LowTemp = 12, Condition = "Sunny", ChanceOfRain = 10 },
                    new WeatherForecast { Date = DateTime.Now.AddDays(2), HighTemp = 19, LowTemp = 13, Condition = "Cloudy", ChanceOfRain = 30 }
                }
            };
        }
    }
}