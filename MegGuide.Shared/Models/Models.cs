using System.Text.Json;

namespace MegGuide.Shared.Models
{
    public class Guide
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public List<string> Languages { get; set; } = new();
        public List<string> Specialties { get; set; } = new();
        public decimal HourlyRate { get; set; }
        public decimal DailyRate { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public string ProfileImage { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public bool IsAvailable { get; set; }
        public Location Location { get; set; } = new();
        public List<string> Photos { get; set; } = new();
        public string ContactPhone { get; set; } = string.Empty;
        public List<DateTime> AvailableDates { get; set; } = new();
        public string CertificationBody { get; set; } = string.Empty;
    }

    public class Location
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Address { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
    }

    public class Experience
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Adventure, Cultural, Spiritual, Culinary, etc.
        public TimeSpan Duration { get; set; }
        public decimal Price { get; set; }
        public Location Location { get; set; } = new();
        public List<string> Images { get; set; } = new();
        public int GuideId { get; set; }
        public Guide? Guide { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public string DifficultyLevel { get; set; } = string.Empty;
        public List<string> Includes { get; set; } = new();
        public List<string> Requirements { get; set; } = new();
        public string BestSeason { get; set; } = string.Empty;
        public int MaxGroupSize { get; set; }
    }

    public class Village
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Location Location { get; set; } = new();
        public List<string> Images { get; set; } = new();
        public string Culture { get; set; } = string.Empty;
        public List<string> Attractions { get; set; } = new();
        public List<Experience> Experiences { get; set; } = new();
        public string ContactPerson { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public bool HasHomestay { get; set; }
        public bool HasLocalCuisine { get; set; }
        public string PopularFestivals { get; set; } = string.Empty;
    }

    public class RoadTrip
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TimeSpan Duration { get; set; }
        public List<RoadTripStop> Stops { get; set; } = new();
        public double TotalDistance { get; set; }
        public string DifficultyLevel { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new();
        public string BestSeason { get; set; } = string.Empty;
        public List<string> Highlights { get; set; } = new();
        public string RoadConditions { get; set; } = string.Empty;
        public decimal EstimatedCost { get; set; }
    }

    public class RoadTripStop
    {
        public int Order { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Location Location { get; set; } = new();
        public TimeSpan RecommendedStayTime { get; set; }
        public List<string> Activities { get; set; } = new();
        public string Type { get; set; } = string.Empty; // Viewpoint, Food, Rest, Experience, etc.
        public List<string> Images { get; set; } = new();
        public string BestTimeToVisit { get; set; } = string.Empty;
    }

    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GuideId { get; set; }
        public Guide? Guide { get; set; }
        public int? ExperienceId { get; set; }
        public Experience? Experience { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime TravelDate { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } = string.Empty; // Pending, Confirmed, Completed, Cancelled
        public string SpecialRequests { get; set; } = string.Empty;
        public int GroupSize { get; set; }
        public string ContactPreference { get; set; } = string.Empty;
        public List<BookingMessage> Messages { get; set; } = new();
    }

    public class BookingMessage
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public bool IsFromGuide { get; set; }
    }

    public class Alert
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Weather, Event, Experience, Festival, Road
        public Location Location { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Priority { get; set; } = string.Empty; // High, Medium, Low
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string ActionUrl { get; set; } = string.Empty;
    }

    public class UserProfile
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public List<string> Interests { get; set; } = new();
        public string TravelStyle { get; set; } = string.Empty; // Solo, Family, Group, Photographer, etc.
        public List<string> PreferredLanguages { get; set; } = new();
        public Location CurrentLocation { get; set; } = new();
        public string SubscriptionTier { get; set; } = "Free";
        public DateTime SubscriptionExpiry { get; set; }
        public List<int> FavoriteGuides { get; set; } = new();
        public List<int> FavoriteExperiences { get; set; } = new();
        public string IdCardType { get; set; } = string.Empty;
        public string IdCardNumber { get; set; } = string.Empty;
        public string IdCardImage { get; set; } = string.Empty;
    }

    public class Subscription
    {
        public string Tier { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal MonthlyPrice { get; set; }
        public decimal YearlyPrice { get; set; }
        public List<string> Features { get; set; } = new();
        public bool IsPopular { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class LiveUpdate
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty; // Suggestion, Alert, Weather, Event
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Location Location { get; set; } = new();
        public DateTime Timestamp { get; set; }
        public string ActionType { get; set; } = string.Empty; // Navigate, Book, Call, View
        public string ActionData { get; set; } = string.Empty;
        public bool RequiresSubscription { get; set; }
        public string Priority { get; set; } = string.Empty;
    }

    public class WeatherInfo
    {
        public string Location { get; set; } = string.Empty;
        public int Temperature { get; set; }
        public string Condition { get; set; } = string.Empty;
        public int Humidity { get; set; }
        public string WindSpeed { get; set; } = string.Empty;
        public string Visibility { get; set; } = string.Empty;
        public List<WeatherForecast> Forecast { get; set; } = new();
        public string TravelRecommendation { get; set; } = string.Empty;
    }

    public class WeatherForecast
    {
        public DateTime Date { get; set; }
        public int HighTemp { get; set; }
        public int LowTemp { get; set; }
        public string Condition { get; set; } = string.Empty;
        public int ChanceOfRain { get; set; }
    }
}