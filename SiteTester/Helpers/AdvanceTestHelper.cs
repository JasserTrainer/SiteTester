using System;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OWASPZAPDotNetAPI;
using SiteTester.Models;
namespace SiteTester.Helpers
{
    public static class AdvanceTestHelper
    {
        public static async Task<string> SpiderSite(string zapApiUrl, string apiKey, string targetUrl)
        {
            ////Console.WriteLine("[*] Starting ZAP Spider...");

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string apiUrl = $"{zapApiUrl}/JSON/spider/action/scan/?url={targetUrl}&apikey={apiKey}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        ////Console.WriteLine("[+] ZAP Spider initiated successfully");
                        return "Spider initiated successfully";
                    }
                    else
                    {
                        ////Console.WriteLine($"[-] ZAP Spider initiation failed. Status Code: {response.StatusCode}");
                        return $"Spider initiation failed. Status Code: {response.StatusCode}";
                    }
                }
                catch (Exception ex)
                {
                    ////Console.WriteLine($"[-] Error during ZAP Spider initiation: {ex.Message}");
                    return $"Error during ZAP Spider initiation: {ex.Message}";
                }
            }
        }

        public static async Task<string> ScanSite(string zapApiUrl, string apiKey, string targetUrl)
        {
            ////Console.WriteLine("[*] Starting ZAP Active Scan...");

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string apiUrl = $"{zapApiUrl}/JSON/ascan/action/scan/?url={targetUrl}&recurse=true&apikey={apiKey}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        ////Console.WriteLine("[+] ZAP Active Scan initiated successfully");
                        return "Active Scan initiated successfully";
                    }
                    else
                    {
                        ////Console.WriteLine($"[-] ZAP Active Scan initiation failed. Status Code: {response.StatusCode}");
                        return $"Active Scan initiation failed. Status Code: {response.StatusCode}";
                    }
                }
                catch (Exception ex)
                {
                    ////Console.WriteLine($"[-] Error during ZAP Active Scan initiation: {ex.Message}");
                    return $"Error during ZAP Active Scan initiation: {ex.Message}";
                }
            }
        }

        public static async Task<List<AlertModel>> GetZapAlerts(string zapApiUrl,string siteUrl ,string apiKey,int scanId)
        {
            ////Console.WriteLine("[*] Retrieving ZAP Alerts...");

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    
                    string apiUrl = $"{zapApiUrl}/JSON/core/view/alerts/?baseurl={siteUrl}&start=0&count=250&apikey={apiKey}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        
                        AlertResponse apiResponse = JsonConvert.DeserializeObject<AlertResponse>(responseBody);

                        // Access the list of alerts
                        List<AlertModel> alerts = apiResponse.Alerts;

                        return alerts;
                    }
                    else
                    {
                        return null; //$"Error: {response.StatusCode} - {response.ReasonPhrase}";
                    }
                }
                catch (Exception ex)
                {
                    return null;//$"Error: {ex.Message}";
                }
            }
        }

        static string FormatAlerts(JArray alertsArray)
        {
            // Format the alerts for printing
            if (alertsArray.Count > 0)
            {
                var formattedAlerts = "";
                foreach (var alert in alertsArray)
                {
                    formattedAlerts += $"Alert: {alert["alert"]} | Risk: {alert["risk"]} | Description: {alert["description"]}\n";
                }
                return formattedAlerts;
            }
            else
            {
                return "No alerts found.";
            }
        }
        public static async Task<string> GetCollaboratorInteractions(string apiUrl, string apiKey)
        {
            using (var httpClient = new HttpClient())
            {
                // Add API key to the request header if required by your Burp Suite configuration
                if (!string.IsNullOrEmpty(apiKey))
                {
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"API-key {apiKey}");
                }

                try
                {
                    // Make a GET request to the Collaborator interactions endpoint
                    var response = await httpClient.GetAsync($"{apiUrl}collaborator/interactions");

                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        // Read and print the response content (Collaborator interactions)
                        string responseBody = await response.Content.ReadAsStringAsync();
                        ////Console.WriteLine("Collaborator Interactions:");
                        return (responseBody);
                    }
                    else
                    {
                        return ($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    return ($"Error: {ex.Message}");
                }
            }

            static string ResolveIpAddress(string url)
            {
                try
                {
                    IPAddress[] addresses = Dns.GetHostAddresses(url);

                    // Choose the first IP address from the list
                    if (addresses.Length > 0)
                    {
                        return addresses[0].ToString();
                    }
                }
                catch (Exception ex)
                {
                    ////Console.WriteLine($"Error resolving IP address: {ex.Message}");
                }

                return null;
            }
        }
    }
}
