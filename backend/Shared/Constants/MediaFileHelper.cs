using Shared.Abstractions;

namespace Shared.Constants;

public class MediaFileHelper
{
    public static Dictionary<string, string> MediaTypes = new Dictionary<string, string>
    {
        { ".html", "text/html" },
        { ".htm", "text/html" },
        { ".css", "text/css" },
        { ".js", "text/javascript" },
        { ".txt", "text/plain" },
        
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".png", "image/png" },
        { ".gif", "image/gif" },
        { ".webp", "image/webp" },
        { ".svg", "image/svg+xml" },
        { ".ico", "image/x-icon" },
        { ".avif", "image/avif" },
        
        { ".json", "application/json" },
        { ".pdf", "application/pdf" },
        { ".xml", "application/xml" },
        { ".zip", "application/zip" },
        { ".7z", "application/x-7z-compressed" },
        
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
        { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" },
        
        { ".mp3", "audio/mpeg" },
        { ".wav", "audio/wav" },
        { ".mp4", "video/mp4" },
        { ".webm", "video/webm" },

        { ".woff", "font/woff" },
        { ".woff2", "font/woff2" },
        { ".ttf", "font/ttf" },
        
        { ".bin", "application/octet-stream" }
    };
}