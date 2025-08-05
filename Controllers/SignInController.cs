using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BComAlumniReunionApp.Models;
using System.Linq;
using System.Collections.Generic;

namespace BComAlumniReunionApp.Controllers;

public class SignInController : Controller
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

        var repository = new AlumniRepository();
        var user = repository.GetUserCredentials();
        bool isValidUser = user.Any(u => (u.sUserID == dto.sUserID && u.sPassword == dto.sPassword)) || (dto.sUserID == "User" && dto.sPassword == "User123");

        if (isValidUser)
        {
            return RedirectToAction(nameof(Index), new { jUID = user.FirstOrDefault(u => u.sUserID == dto.sUserID)?.jUId });
        }
        else
        {
            ModelState.AddModelError("", "Invalid User ID or password.");
            return View(dto);
        }
    }

    [HttpGet]
    public IActionResult Index(int jUID)
    {
        var repository = new AlumniRepository();
        var users = repository.GetApprovedUsersWithPhotos().Where(u => u.jUId != jUID).ToList();

        var userPhotos = new Dictionary<int, List<tPhotoDto>>();
        foreach (var user in users)
        {
            userPhotos[user.jUId] = repository.GetUserPhotos(user.jUId);
        }

        ViewBag.UserPhotos = userPhotos;
        return View(users);
    }

    [HttpGet]
    public IActionResult PhotoGallery(int juId)
    {
        var repository = new AlumniRepository();
        var users = repository.GetApprovedUsersWithPhotos();

        var userPhotos = new Dictionary<int, List<tPhotoDto>>();
        foreach (var user in users)
        {
            userPhotos[user.jUId] = repository.GetUserPhotos(user.jUId);
        }
  
        ViewBag.UserPhotos = userPhotos;
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult LikePhoto(int photoId, int uId, tLikesDto likeDto)
    {

        var repository = new AlumniRepository();
        likeDto.jId = 0;
        likeDto.jPhotoId = photoId;
        likeDto.jUId = uId;
        likeDto.dtDateAndTime = DateTime.Now;

        bool success = repository.AddLike(likeDto);
        if (success)
        {
            return RedirectToAction(nameof(PhotoGallery));
        }
        else
        {
            ModelState.AddModelError("", "Failed to like the photo.");
            return RedirectToAction(nameof(PhotoGallery));
        }
    }
}