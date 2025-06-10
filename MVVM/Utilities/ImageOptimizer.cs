using SkiaSharp;

namespace PUC.MVVM.Utilities
{
    public static class ImageOptimizer
    {
        public static async Task<string> OptimizeAsync(
            string inputPath,
            int maxDimension = 1200,
            int quality = 80)
        {
            // 1) Carica e decodifica
            using var input = File.OpenRead(inputPath);
            using var original = SKBitmap.Decode(input);

            // 2) Calcola nuova dimensione
            float scale = Math.Min(
                (float)maxDimension / original.Width,
                (float)maxDimension / original.Height);
            int newW = (int)(original.Width * scale);
            int newH = (int)(original.Height * scale);

            // 3) Ridimensiona
            using var resized = original.Resize(
                new SKImageInfo(newW, newH),
                SKFilterQuality.Medium);

            // 4) Encode JPEG
            using var image = SKImage.FromBitmap(resized);
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality);

            // 5) Salva in cache
            string cache = FileSystem.CacheDirectory;
            string outFile = Path.Combine(
                cache, $"IMG_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");
            using var outStream = File.OpenWrite(outFile);
            data.SaveTo(outStream);

            return outFile;
        }
    }
}
