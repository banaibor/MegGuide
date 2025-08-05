using MegGuide.Shared.Models;

namespace MegGuide.Shared.Services
{
    public interface IImageService
    {
        string GetImagePath(string imagePath);
        string GetDefaultImage(string category);
        string GetFallbackImage();
        string GetPlaceImage(int index);
        string GetPersonImage(int index);
        string GetRandomPlaceImage();
        string GetRandomPersonImage();
    }

    public class ImageService : IImageService
    {
        private readonly IFormFactor _formFactor;
        private readonly Random _random = new();

        public ImageService(IFormFactor formFactor)
        {
            _formFactor = formFactor;
        }

        public string GetImagePath(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return GetFallbackImage();

            var platform = _formFactor.GetPlatform();

            // For MAUI platforms
            if (platform.Contains("Android") || platform.Contains("iOS") || platform.Contains("Windows"))
            {
                // In MAUI, images in Resources/Images are accessed by filename only
                var fileName = System.IO.Path.GetFileName(imagePath);
                return string.IsNullOrEmpty(fileName) ? GetFallbackImage() : fileName;
            }
            else
            {
                // For web platforms, images are in wwwroot
                return imagePath.StartsWith("/") ? imagePath : $"/{imagePath}";
            }
        }

        public string GetDefaultImage(string category)
        {
            return category.ToLower() switch
            {
                "hero" => GetPlaceImage(1), // Use first place image for hero
                "experience" => GetRandomPlaceImage(),
                "village" => GetRandomPlaceImage(),
                "guide" => GetRandomPersonImage(),
                "gallery" => GetRandomPlaceImage(),
                "recommendation" => GetRandomPlaceImage(),
                _ => GetFallbackImage()
            };
        }

        public string GetFallbackImage()
        {
            // Use the existing dotnet_bot.svg as the universal fallback
            return "dotnet_bot.svg";
        }

        public string GetPlaceImage(int index)
        {
            // Ensure index is within valid range (1-9)
            var validIndex = Math.Max(1, Math.Min(9, index));
            return $"Assets/places ({validIndex}).jpg";
        }

        public string GetPersonImage(int index)
        {
            // Ensure index is within valid range (1-5)
            var validIndex = Math.Max(1, Math.Min(5, index));
            return $"Assets/people ({validIndex}).jpg";
        }

        public string GetRandomPlaceImage()
        {
            var randomIndex = _random.Next(1, 10); // 1-9
            return GetPlaceImage(randomIndex);
        }

        public string GetRandomPersonImage()
        {
            var randomIndex = _random.Next(1, 6); // 1-5
            return GetPersonImage(randomIndex);
        }
    }
}