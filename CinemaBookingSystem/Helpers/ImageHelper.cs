namespace CinemaBookingSystem.Helpers
{
    public static class ImageHelper
    {
        public static string? Save(IFormFile? file, string folderName)
        {
            if (file == null || file.Length == 0)
                return null;

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", folderName);

            using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                file.CopyTo(stream);
            }

            return fileName;
        }

        public static void Delete(string? fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", folderName, fileName);
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
    }
}