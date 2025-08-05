using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BComAlumniReunionApp.Models;
using Microsoft.Identity.Client;

namespace BComAlumniReunionApp.Controllers;

public class AdminController : Controller
{
    [HttpGet]
    public IActionResult SignIn()
    {
        return View();
    }


    [HttpPost]
    public IActionResult SignIn(tUserCredentialsDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        bool isValidAdmin = (dto.sUserID == "Admin" && dto.sPassword == "Admin123");
        if (isValidAdmin)
        {
            return RedirectToAction("Index");
        }
        else
        {
            ModelState.AddModelError("", "Invalid Admin ID or password.");
            return View(dto);
        }
    }

    [HttpGet]
    public IActionResult Index(AdminViewModel model)
    {
        List<AdminViewModel> adminViewModels = new AlumniRepository().GetAllUsersForAdmin();
        var repository = new AlumniRepository();
        var userPhotos = new Dictionary<int, List<tPhotoDto>>();
        foreach (var adminViewModel in adminViewModels)
        {
            userPhotos[adminViewModel.jUId] = repository.GetUserPhotos(adminViewModel.jUId);
        }

        ViewBag.UserPhotos = userPhotos;
        
        return View(adminViewModels);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateUserStatus(int uId, string status, string? adminRemark = null)
    {
        
        var repository = new AlumniRepository();
        
        bool success = repository.UpdateUserStatus(uId, status, adminRemark);
            
        if (success)
        {

            var users = repository.GetUserById(uId);
            if (users.Count > 0)
            {
                var user = users[0];
                string mobileNumber = user.sMobileNumber1;
                    
                if (!string.IsNullOrEmpty(mobileNumber))
                {
                    string userID = mobileNumber;
                    string password = mobileNumber.Substring(mobileNumber.Length - 4);
                    
                    repository.SaveUserCredentials(uId, userID, password);
                }
            }
            

            return RedirectToAction("Index", new { message = "User status updated successfully!" });
        }
        else
        {
            return RedirectToAction("Index", new { message = "Failed to update user status." });
        }

    }

    [HttpGet]
    public IActionResult ViewDetails(int uId)
    {
        var repository = new AlumniRepository();
        var users = repository.GetUserById(uId);
        
        var userPhotos = new Dictionary<int, List<tPhotoDto>>();
        foreach (var user in users)
        {
            userPhotos[user.jUId] = repository.GetUserPhotos(user.jUId);
        }
        ViewBag.UserPhotos = userPhotos;
        
        return View(users);
    }

}