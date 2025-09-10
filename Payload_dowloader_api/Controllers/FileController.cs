using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using System;

namespace FileDownloadAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly string _basePath = @"C:\Users\LIKHITH KS\Desktop"; // Root folder path

        /// <summary>
        /// Download file based on folderKey and requested datetime.
        /// It will return the first file with datetime greater than requestedDate.
        /// </summary>
        /// <param name="folderKey">Folder name or identifier</param>
        /// <param name="requestedDate">Datetime in format yyyy-MM-dd HH:mm:ss</param>
        /// <returns>File for download</returns>
        [HttpGet("download")]
        public IActionResult DownloadFile(string folderKey, DateTime requestedDate)
        {
            // Step 1: Find folder
            string folderName = $"Esya.{folderKey}.service";
            string folderPath = Path.Combine(_basePath, folderName);

            string lastfolder = @"Logs\Info";
            string finalPath = Path.Combine(folderPath, lastfolder);

            if (!Directory.Exists(finalPath))
                return NotFound($"Folder not found: {finalPath}");
            //------------------------------------------------------------------------------------------ check Error
            // Step 2: Get all files
            var files = Directory.GetFiles(finalPath);

            // Step 3: Extract datetime from filename and filter
            var candidateFile = files
                .Select(f =>
                {
                    string fileName = Path.GetFileNameWithoutExtension(f);

                    // Example filename: Archived_API_Data_Push_2025-08-13 06_01_25.7662
                    if (!fileName.StartsWith("Archived_API_Data_Push_"))
                        return null;

                    string datePart = fileName.Replace("Archived_API_Data_Push_", "");

                    if (DateTime.TryParseExact(
                            datePart,
                            "yyyy-MM-dd HH_mm_ss.ffff",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None,
                            out DateTime parsedDate))
                    {
                        return new { FilePath = f, FileDate = parsedDate };
                    }

                    return null;
                })
                .Where(x => x != null && x.FileDate > requestedDate) // only greater than requested
                .OrderBy(x => x.FileDate) // pick the smallest greater
                .FirstOrDefault();

            if (candidateFile == null)
                return NotFound($"No file found greater than {requestedDate} in {folderPath}");

            string filePath = candidateFile.FilePath;

            // Step 4: Return file for download
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            string fileName = Path.GetFileName(filePath);

            return File(fileBytes, "application/octet-stream", fileName);
        }
    }
}
