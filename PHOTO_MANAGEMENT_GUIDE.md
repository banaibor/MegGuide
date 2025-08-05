# MegGuide Photo Management Guide

## How to Add and Use Photos in Your MegGuide App

Your MegGuide app now has comprehensive photo support across both Web and MAUI platforms. Here's how to add and manage photos effectively.

## ?? Folder Structure for Photos

### For MAUI App (Android, iOS, Windows)
Place your photos in: `MegGuide\Resources\Images\`

```
MegGuide\Resources\Images\
??? hero\
?   ??? meghalaya-landscape.jpg
?   ??? shillong-hills.jpg
??? experiences\
?   ??? living-root-bridge.jpg
?   ??? mawlynnong-village.jpg
?   ??? cherrapunji-waterfalls.jpg
?   ??? dawki-river.jpg
?   ??? shillong-peak.jpg
??? villages\
?   ??? mawlynnong.jpg
?   ??? kongthong.jpg
?   ??? nongriat.jpg
?   ??? nohkalikai.jpg
??? guides\
?   ??? khyrmen-syiemlieh.jpg
?   ??? banteilang-majaw.jpg
?   ??? donkupar-kharkongor.jpg
?   ??? wansuk-rynjah.jpg
??? gallery\
?   ??? thumbs\
?   ?   ??? root-bridge-thumb.jpg
?   ?   ??? umiam-thumb.jpg
?   ?   ??? mawlynnong-thumb.jpg
?   ??? root-bridge-full.jpg
?   ??? umiam-full.jpg
?   ??? mawlynnong-full.jpg
??? weather\
?   ??? sunny.jpg
?   ??? cloudy.jpg
?   ??? rainy.jpg
?   ??? partly-cloudy.jpg
??? recommendations\
?   ??? laitlum-sunset.jpg
?   ??? root-bridge-trek.jpg
?   ??? village-festival.jpg
??? defaults\
?   ??? experience-default.jpg
?   ??? guide-default.jpg
?   ??? village-default.jpg
?   ??? placeholder.jpg
??? branding\
    ??? megguide-logo.png
```

### For Web App
Place your photos in: `MegGuide.Shared\wwwroot\` (same folder structure)

## ?? Photo Requirements

### Recommended Specifications
- **Format**: JPG, PNG, WebP
- **Hero Images**: 1920x1080px (16:9 ratio)
- **Experience Cards**: 400x300px (4:3 ratio)
- **Gallery Thumbnails**: 300x200px
- **Gallery Full Images**: 1200x800px
- **Guide Profiles**: 300x300px (square)
- **Village Images**: 400x300px

### File Size Guidelines
- **Thumbnails**: < 100KB
- **Card Images**: < 300KB
- **Full Gallery Images**: < 800KB
- **Hero Images**: < 1MB

## ?? How Photos Are Used in the App

### 1. Home Page
- **Hero Section**: Large landscape image of Meghalaya
- **Featured Experiences**: Dynamic cards with experience photos
- **Photo Gallery**: Grid of thumbnail images with hover effects
- **Weather Card**: Background weather-related images
- **Recommendations**: Contextual images for daily recommendations

### 2. Experience Pages
- **Card Images**: Main photo for each experience
- **Gallery**: Multiple photos for each experience
- **Background Images**: Category-specific backgrounds

### 3. Guide Profiles
- **Profile Photos**: Professional headshots
- **Action Photos**: Guides in action during tours
- **Portfolio**: Multiple photos showcasing their work

### 4. Village Pages
- **Main Images**: Beautiful shots of each village
- **Cultural Photos**: Traditional activities and festivals
- **Landscape Photos**: Scenic views and landmarks

## ?? Implementation Details

### Dynamic Image Loading
The app automatically handles image paths for different platforms:

```csharp
// In Razor components
<img src="@GetImagePath("experiences/living-root-bridge.jpg")" alt="Living Root Bridge" />

// The GetImagePath method automatically:
// - For MAUI: Returns "Resources/Images/experiences/living-root-bridge.jpg"
// - For Web: Returns "/experiences/living-root-bridge.jpg"
```

### Image Service Features
- **Platform Detection**: Automatically detects Web vs MAUI
- **Fallback Images**: Shows default images if specific photos are missing
- **Path Resolution**: Handles different path formats for each platform
- **Image Validation**: Checks if images exist before loading

### Enhanced Features
1. **Photo Gallery Modal**: Click any gallery image to view full-size
2. **Hover Effects**: Beautiful animations on image hover
3. **Lazy Loading**: Images load only when needed
4. **Responsive Design**: Images adapt to different screen sizes
5. **Error Handling**: Graceful fallbacks for missing images

## ?? Platform-Specific Notes

### MAUI (Mobile/Desktop)
- Images are embedded in the app bundle
- Access via `Resources/Images/` path
- Automatic scaling for different screen densities
- Offline availability

### Web (Blazor)
- Images served from `wwwroot` folder
- Can be cached by browsers
- Support for modern image formats
- CDN integration possible

## ?? CSS Styling

The app includes comprehensive CSS for:
- **Image Containers**: Proper sizing and cropping
- **Hover Effects**: Smooth animations and overlays
- **Loading States**: Placeholder animations
- **Responsive Behavior**: Mobile-friendly layouts
- **Dark Mode Support**: Automatic adaptation

## ?? Photo Checklist

### Essential Photos to Add:
- [ ] Hero landscape image of Meghalaya
- [ ] Living Root Bridge photos (multiple angles)
- [ ] Mawlynnong village photos
- [ ] Cherrapunji waterfall photos
- [ ] Dawki river crystal clear water photos
- [ ] Shillong city and peak photos
- [ ] Guide profile photos (professional shots)
- [ ] Traditional Khasi/Garo cultural photos
- [ ] Festival and celebration photos
- [ ] Local cuisine and handicraft photos
- [ ] Weather condition photos
- [ ] Default placeholder images

### Photo Sources
1. **Official Tourism Board**: Meghalaya Tourism photos
2. **Professional Photography**: Hire local photographers
3. **User-Generated Content**: With proper permissions
4. **Stock Photography**: Ensure proper licensing
5. **Community Contributions**: From guides and locals

## ?? Getting Started

1. **Create the folder structure** in `MegGuide\Resources\Images\`
2. **Add your photos** following the naming conventions
3. **Build and run** the app to see your photos in action
4. **Test on different platforms** to ensure compatibility

## ?? Pro Tips

1. **Optimize Images**: Use tools like TinyPNG for compression
2. **Consistent Naming**: Use descriptive, lowercase filenames
3. **Multiple Formats**: Provide WebP for modern browsers
4. **Backup Originals**: Keep high-resolution originals
5. **Version Control**: Consider Git LFS for large images
6. **Performance**: Monitor app size with many images

## ?? Updates and Maintenance

- Regularly update seasonal photos
- Add new experiences and guide photos
- Refresh village and landmark photos
- Update weather-related images
- Maintain consistency in image quality and style

Your MegGuide app is now ready to showcase the beautiful landscapes, rich culture, and amazing people of Meghalaya through stunning photography! ???