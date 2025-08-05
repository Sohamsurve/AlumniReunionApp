using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BComAlumniReunionApp.Models;

namespace BComAlumniReunionApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;


    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult OTPAuth()
    {
        return View();
    }

    [HttpPost]
    public IActionResult OTPAuth(tOTPVerificationDto otp)
    {
        ModelState.Remove(nameof(otp.sOTP));
        ModelState.Remove(nameof(otp.sEnteredOTP));

        if (ModelState.IsValid)
        {
            var random = new Random();
            var generatedOTP = random.Next(1000, 9999).ToString();
            return RedirectToAction(nameof(Verify), new { sOTP = generatedOTP, sMobileNumber = otp.sMobileNumber });
        }
        return View(otp);
    }

    [HttpGet]
    public IActionResult Verify(string sOTP, string sMobileNumber)
    {
        var model = new tOTPVerificationDto
        {
            sOTP = sOTP,
            sMobileNumber = sMobileNumber
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult Verify(tOTPVerificationDto dto)
    {
        if (string.IsNullOrEmpty(dto.sEnteredOTP))
        {
            ModelState.AddModelError(nameof(dto.sEnteredOTP), "Please enter the OTP.");
        }

        dto.bIsVerified = dto.sOTP == dto.sEnteredOTP;

        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        if (!dto.bIsVerified)
        {
            ModelState.AddModelError(nameof(dto.sEnteredOTP), "Incorrect OTP. Please try again.");
            return View(dto);
        }

        return RedirectToAction(nameof(RegistrationForm), new { sMobileNumber = dto.sMobileNumber });
    }


    [HttpGet]
    public IActionResult RegistrationForm(string sMobileNumber)
    {
        ViewBag.MobileNumber = sMobileNumber;
        ViewBag.Cities = new AlumniRepository().GetCity();
        return View();
    }


    [HttpPost]
    public IActionResult RegistrationForm(tUsersDto user, IFormFile Recent, IFormFile Old, IFormFile Family)
    {
        ModelState.Remove(nameof(user.jUId));
        ModelState.Remove(nameof(user.sUserStatus));
        ModelState.Remove(nameof(user.sBusinessOrCompanyName));
        ModelState.Remove(nameof(user.sAdminRemark));


        if (Recent == null || Recent.Length == 0)
        {
            ModelState.AddModelError("Recent", "Recent photo is required.");
        }

        if (Old == null || Old.Length == 0)
        {
            ModelState.AddModelError("Old", "Old photo is required.");
        }

        if (Family == null || Family.Length == 0)
        {
            ModelState.AddModelError("Family", "Family photo is required.");
        }


        user.sUserStatus = "Pending";


        // if (!ModelState.IsValid)
        // {
        //     foreach (var error in ModelState)
        //     {
        //         foreach (var subError in error.Value.Errors)
        //         {
        //             _logger.LogError($"ModelState Error - Key: {error.Key}, Error: {subError.ErrorMessage}");
        //         }
        //     }
        // }

        if (ModelState.IsValid)
        {
            var photos = new List<tPhotoDto>();


            if (Recent != null && Recent.Length > 0)
            {
                using var ms = new MemoryStream();
                Recent.CopyTo(ms);
                photos.Add(new tPhotoDto
                {
                    abPhoto = ms.ToArray(),
                    sPhotoType = "Recent",
                    dtUploadDate = DateTime.Now
                });
            }


            if (Old != null && Old.Length > 0)
            {
                using var ms = new MemoryStream();
                Old.CopyTo(ms);
                photos.Add(new tPhotoDto
                {
                    abPhoto = ms.ToArray(),
                    sPhotoType = "Old",
                    dtUploadDate = DateTime.Now
                });
            }


            if (Family != null && Family.Length > 0)
            {
                using var ms = new MemoryStream();
                Family.CopyTo(ms);
                photos.Add(new tPhotoDto
                {
                    abPhoto = ms.ToArray(),
                    sPhotoType = "Family",
                    dtUploadDate = DateTime.Now
                });
            }


            var repository = new AlumniRepository();
            var userId = repository.SaveUser(user, photos);

            if (userId > 0)
            {
                return RedirectToAction(nameof(Thanks));
            }

        }


        ViewBag.MobileNumber = user.sMobileNumber1;
        ViewBag.Cities = new AlumniRepository().GetCity();
        return View(user);
    }
    public IActionResult Thanks()
    {
        return View();
    }
        
}
