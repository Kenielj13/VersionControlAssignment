using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using VersionControlAssignment.Models;

namespace VersionControlAssignment.Controllers
{
    public class NameController : Controller
    {
    public IActionResult Welcome(string name)
        {
            ViewBag.Name = name;
            return View();
        }
    }
}
