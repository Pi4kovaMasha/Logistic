using System;

namespace Logistic.Helpers
{
    public static class DocumentNumberHelper
    {
        public static string Generate(string prefix)
        {
            return string.Format("{0}-{1}", prefix, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
        }
    }
}
