using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Helper
{
    public static class BaseRequestExtensions
    {
        /// <summary>الحقول المشتركة + الاختيارية حسب الـ Interfaces</summary>
        public static Dictionary<string, string?> ToFields(this BaseRequest req)
        {
            return req.ToFields();
        }

        /// <summary>كل الملفات (base + interfaces)</summary>
        public static List<KeyValuePair<string, IFormFile>> ToFiles(this BaseRequest req)
        {
            return req.ToFiles();
        }
    }
}

