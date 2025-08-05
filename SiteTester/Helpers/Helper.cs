using HtmlAgilityPack;
using System.Security.Cryptography;
using System.Text;

namespace SiteTester.Helper
{
    public static class Helper
    {
        public static string GenerateSHA256String(string inputString)
        {
            SHA256 sha256 = SHA256Managed.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(inputString);
            byte[] hash = sha256.ComputeHash(bytes);
            return GetStringFromHash(hash);
        }
        public static string GetStringFromHash(byte[] hash)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                result.Append(hash[i].ToString("X2"));
            }
            //Console.WriteLine(result.Length);
            return result.ToString();
        }
        public static string GetHtmlContent(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = client.GetAsync(url).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        public static async Task<bool> CheckSecureConnection(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                return response.RequestMessage.RequestUri.Scheme == Uri.UriSchemeHttps;
            }
        }

        public static async Task<bool> CheckSecurityHeaders(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);

                // Check for security headers (you can add more headers as needed)
                return response.Headers.Contains("Strict-Transport-Security") &&
                       response.Headers.Contains("X-Content-Type-Options") &&
                       response.Headers.Contains("X-Frame-Options") &&
                       response.Headers.Contains("Content-Security-Policy");
            }
        }


        public static bool CheckSecureConnectionMechnasim(string url)
        {
            // Perform any necessary validation on the URL before making the check
            // This example assumes a basic validation; you may need more robust validation in a real-world scenario

            // Construct the URI
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
            {
                // Check if the URI uses HTTPS
                return uri.Scheme == Uri.UriSchemeHttps;
            }

            return false;
        }
        public static bool CheckForLocalStorage(string htmlContent)
        {
            HtmlDocument document = new HtmlDocument();
            document.LoadHtml(htmlContent);

            foreach (var scriptNode in document.DocumentNode.SelectNodes("//script"))
            {
                string scriptCode = scriptNode.InnerHtml;

                // Perform checks for local storage operations in the script code
                if (scriptCode.Contains("localStorage") || scriptCode.Contains("sessionStorage"))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
