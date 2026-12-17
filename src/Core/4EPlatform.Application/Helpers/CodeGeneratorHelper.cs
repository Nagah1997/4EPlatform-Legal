

namespace _4EPlatform.Application.Helpers
{
    public static class CodeGeneratorHelper
    {
        private static readonly Random _random = new Random();
        private static readonly object _lock = new object();

        public static string GenerateCode()
        {
            lock (_lock)
            {
                // رقم عشوائي
                var randomNumber = _random.Next(0, 1000000);

                // جزء من الوقت يقلل التكرار
                var ticksPart = (int)(DateTime.Now.Ticks % 1000);

                // دمجهم مع الحفاظ على 6 أرقام فقط
                var finalNumber = (randomNumber + ticksPart) % 1000000;

                return finalNumber.ToString("D6") + "#";
            }
        }
    }
}
