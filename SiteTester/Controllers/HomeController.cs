using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SiteTester.Helper;
using SiteTester.Models;
using System;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Web;
using Microsoft.EntityFrameworkCore;
using SiteTester.Helpers;
using System.Net;
using Microsoft.AspNetCore.Http;

namespace SiteTester.Controllers
{
    public class HomeController : Controller
    {
        private static List<AlertModel> alerts;
        private readonly ILogger<HomeController> _logger;
        private readonly SiteTesterContext _siteTesterContext;

        public HomeController(ILogger<HomeController> logger, SiteTesterContext siteTesterContext)
        {
            _logger = logger;
            _siteTesterContext = siteTesterContext;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return NotFound();
            }
            else
            {
                email = Helper.Helper.GenerateSHA256String(email);
                password = Helper.Helper.GenerateSHA256String(password);
                var user = _siteTesterContext.Users.Where(u => u.Email == email && u.Password == password).FirstOrDefault();
                if (user != null)
                {
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    user.IsLoggedIn = true;
                    _siteTesterContext.Update(user);
                    _siteTesterContext.SaveChanges();
                    return RedirectToAction("TestSite");
                }
                else
                {
                    return NotFound();
                }
            }
            return View();
        }
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registration(string email, string password, string firstname
            , string lastname, string phone, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                return NotFound();
            }
            else
            {
                User user = new User();
                user.Email = Helper.Helper.GenerateSHA256String(email);
                user.Password = Helper.Helper.GenerateSHA256String(password);
                user.IsLoggedIn = false;
                user.Name = firstname + "  " + lastname;
                user.Phone = phone;
                _siteTesterContext.Add(user);
                _siteTesterContext.SaveChanges();
                return RedirectToAction("Login");
            }
        }
        public IActionResult TestSite()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View(_siteTesterContext.Sites
                    .Where(x => x.UserId == userId).ToList());
            }
           
        }
        public async Task<IActionResult> TestSiteAgainAsync(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                var site = _siteTesterContext.Sites.Find(id);

                if (site == null)
                {
                    return NotFound();
                }
                else
                {
                    string zapApiUrl = "http://localhost:8080";
                    string apiKey = "grgfqasgvn46ac57rfn5scmckk";
                    string targetUrl = site.SiteUrl;/*"https://www.immuniweb.com/"*/
                    string spiderResult = await AdvanceTestHelper.SpiderSite(zapApiUrl, apiKey, targetUrl);
                    string scanResult = await AdvanceTestHelper.ScanSite(zapApiUrl, apiKey, targetUrl);
                    alerts = await AdvanceTestHelper.GetZapAlerts(zapApiUrl, targetUrl, apiKey, 1);
                    if (site == null)
                    {
                        return NotFound("Site not found");
                    }
                    var viewModel = new SecurityResultsViewModel
                    {
                        Site = site,
                        AlertModels = alerts
                    };

                    return View("ScanResult", viewModel);
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> TestSite(string siteURL
            , string description, string keywords)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                if (string.IsNullOrEmpty(siteURL))
                {
                    return NotFound();
                }
                else
                {
                    var mysite = new Site();
                    mysite.SiteUrl = siteURL;
                    mysite.UserId = userId;
                    mysite.Description= description;
                    mysite.KeyWord = keywords;
                    _siteTesterContext.Add(mysite);
                    _siteTesterContext.SaveChanges();
                    var site = _siteTesterContext.Sites.FirstOrDefault(s => s.SiteUrl == siteURL
                    && s.UserId==userId);

                    string zapApiUrl = "http://localhost:8080";
                    string apiKey = "grgfqasgvn46ac57rfn5scmckk";
                    string targetUrl = siteURL;/*"https://www.immuniweb.com/"*/
                    string spiderResult = await AdvanceTestHelper.SpiderSite(zapApiUrl, apiKey, targetUrl);
                    string scanResult = await AdvanceTestHelper.ScanSite(zapApiUrl, apiKey, targetUrl);
                    //HttpContext.Session.SetInt32("ScanId", int.Parse(scanResult));
                    alerts = await AdvanceTestHelper.GetZapAlerts(zapApiUrl, targetUrl, apiKey,1);
                    if (site == null)
                    {
                        return NotFound("Site not found");
                    }
                    var viewModel = new SecurityResultsViewModel
                    {
                        Site = site,
                        AlertModels = alerts
                    };

                    return View("ScanResult", viewModel);
                }
            }
        }
        public IActionResult GetDetails(int Id)
        {
            return View(alerts.ElementAtOrDefault(Id));
        }
        public IActionResult Logout()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Clear();
                return RedirectToAction("Index");
            }
        }

        
    }
}