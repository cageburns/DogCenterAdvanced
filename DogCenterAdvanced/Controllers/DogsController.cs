using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Controllers;

[Authorize(Roles = "Admin,Doctor")]
public class DogsController : Controller
{

    private readonly IDogService _dogService;
    private readonly IMedicalRecordService _medicalRecordService;

    public DogsController(IDogService dogService, IMedicalRecordService medicalRecordService)
    {
        _dogService = dogService;
        _medicalRecordService = medicalRecordService;
    }



    public async Task<IActionResult> Index()
    {
        var dogs = await _dogService.GetAllDogsAsync();

        return View(dogs);
    }



    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var dog = await _dogService.GetDogDetailsByIdAsync(id);

            dog.MedicalRecords = await _medicalRecordService.GetMedicalRecordsByDogIdAsync(id);

            return View(dog);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    //[Authorize(Roles = "Admin")]
    //[HttpGet]
    //public async Task<IActionResult> Create()
    //{
    //    var model = await _dogService.GetDogCreateViewModelAsync();

    //    return View(model);
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create(DogCreateViewModel model)
    //{
    //    if (!ModelState.IsValid)
    //    {
    //        var createModel = await _dogService.GetDogCreateViewModelAsync();

    //        model.Owners = createModel.Owners;

    //        return View(model);
    //    }

    //    await _dogService.CreateDogAsync(model);

    //    TempData["SuccessMessage"] = "Dog record created successfully!";

    //    return RedirectToAction(nameof(Index));
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpGet]
    //public async Task<IActionResult> Edit(int id)
    //{
    //    try
    //    {
    //        var dog = await _dogService.GetDogForEditAsync(id);

    //        return View(dog);
    //    }
    //    catch (ArgumentException)
    //    {
    //        return NotFound();
    //    }
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(int id, DogEditViewModel model)
    //{
    //    if (id != model.Id)
    //    {
    //        return BadRequest();
    //    }

    //    try
    //    {
    //        if (!ModelState.IsValid)
    //        {
    //            var editModel = await _dogService.GetDogForEditAsync(id);

    //            model.Owners = editModel.Owners;

    //            return View(model);
    //        }

    //        await _dogService.EditDogAsync(model);

    //        TempData["SuccessMessage"] = "Dog updated successfully!";

    //        return RedirectToAction(nameof(Index));
    //    }
    //    catch (ArgumentException)
    //    {
    //        return NotFound();
    //    }
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpPost]
    //[ActionName("Delete")]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> DeleteConfirmed(int id)
    //{
    //    try
    //    {
    //        await _dogService.DeleteDogAsync(id);

    //        TempData["SuccessMessage"] = "Dog record deleted successfully!";

    //        return RedirectToAction(nameof(Index));
    //    }
    //    catch (ArgumentException)
    //    {
    //        return NotFound();
    //    }
    //}
}
