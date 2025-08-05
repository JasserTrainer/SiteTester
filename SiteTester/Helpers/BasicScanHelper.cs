using Microsoft.Data.SqlClient;

namespace SiteTester.Helpers
{
    public static class BasicScanHelper
    {
        public async static Task<string> TestSiteAccesspality(string targetUrl)
        {
            string[] vulnerabilities = { "/admin", "/login", "/test" };
            List<string> results = new List<string>();
            using (HttpClient client = new HttpClient())
            {
                foreach (string vulnerability in vulnerabilities)
                {
                    string fullUrl = targetUrl + vulnerability;
                    HttpResponseMessage response = await client.GetAsync(fullUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        results.Add($"[+] Found a potential vulnerability: {fullUrl}");
                    }
                    else
                    {
                        continue;
                    }
                }
                if (results.Count == 0)
                {
                    return ($"[-] Not vulnerable: ");
                }
                else
                {
                    return ("[+] Found a potential vulnerability re check your site accessability policy");
                }

            }
        }
        public async static Task<string> CheckSiteLocalStorage(string targetUrl)
        {
            // Fetch the HTML content of the specified URL
            string htmlContent = Helper.Helper.GetHtmlContent(targetUrl);

            // Check if local storage operations are present in the JavaScript code
            bool usesLocalStorage = Helper.Helper.CheckForLocalStorage(htmlContent);

            if (usesLocalStorage)
            {
                return ($"The website at {targetUrl} is using local storage.");
            }
            else
            {
                return ($"The website at {targetUrl} is not using local storage.");
            }
        }
        public async static Task<string> CheckSQLDataChecker(string connectionString)
        {
            // Replace with your connection string
            //connectionString = "Data Source=your_server;Initial Catalog=your_database;User ID=your_user;Password=your_password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Example: Execute a SQL query

                try
                {
                    string query = "SELECT * FROM Users";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Process data from the database
                                string username = reader["Username"].ToString();
                                string email = reader["Email"].ToString();
                                // Do something with the data
                                return ($"Username: {username}, Email: {email}");
                            }
                        }
                    }
                    connection.Close();
                    return ("NON");
                }
                catch (Exception ex)
                {
                    connection.Close();
                    return ex.Message;
                }

            }

        }
        public async static Task<string> CheckSQLInjection(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Users WHERE username = @username OR 1=1";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Use SqlParameter to safely handle user input
                    command.Parameters.AddWithValue("@username", "sdf");

                    // Execute the query
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Process the results
                        while (reader.Read())
                        {
                            // Do something with the data
                            return ($"User Data is easy to access and maintain via SQL Incection ");
                        }
                    }
                }
            }
            return ("Result");
        }
        public static string CheckSecureConnection(string websiteUrl)
        {
            if (string.IsNullOrEmpty(websiteUrl))
            {
                // Handle the case where the website URL is not provided
                return "Please provide a website URL.";
            }
            else
            {
                // Check if the website uses a secure connection
                bool isSecure = Helper.Helper.CheckSecureConnectionMechnasim(websiteUrl);

                if (isSecure)
                {
                    return $"{websiteUrl} is using a secure Connection Mechnasim (HTTPS).";
                }
                else
                {
                    return $"{websiteUrl} is not using a secure Connection Mechnasim (HTTP).";
                }
            }
        }
        public async static Task<string> CheckSecurity(string websiteUrl)
        {
            if (string.IsNullOrEmpty(websiteUrl))
            {
                return "Please provide a website URL.";
            }

            try
            {
                // Check if the website uses a secure connection
                bool isSecure = await Helper.Helper.CheckSecureConnection(websiteUrl);

                if (isSecure)
                {
                    return $"{websiteUrl} is using a secure connection (HTTPS).";
                }
                else
                {
                    return $"{websiteUrl} is not using a secure connection (HTTP).";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
        public async static Task<string> CheckSecurityHeaders(string websiteUrl)
        {
            if (string.IsNullOrEmpty(websiteUrl))
            {
                return "Please provide a website URL.";
            }

            try
            {

                // Check for security headers
                bool hasSecurityHeaders = await Helper.Helper.CheckSecurityHeaders(websiteUrl);

                if (hasSecurityHeaders)
                {
                    return $"{websiteUrl} has the necessary security headers.";
                }
                else
                {
                    return $"{websiteUrl} is missing some security headers.";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

    }
}
