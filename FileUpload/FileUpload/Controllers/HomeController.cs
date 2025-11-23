using FileUpload.Data;
using FileUpload.Models;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace FileUpload.Controllers
{
    public class HomeController : Controller
    {
        private MyContext _context;
        private IWebHostEnvironment _env;
        public HomeController(IWebHostEnvironment env, MyContext context)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var file = _context.tbl_files.ToList(); ;
            return View(file);
        }
        [HttpPost]
        public IActionResult Index(IFormFile fileName, Files file) 
        {

            string fileExt = Path.GetExtension(fileName.FileName);

            string file_name = Path.GetFileName(fileName.FileName);
            if (fileExt == ".jpg" || fileExt == ".jpeg" || fileExt == ".png") {
                string username = file.username;
                string directoryPath = Path.Combine(_env.WebRootPath, "Images", username);
                Directory.CreateDirectory(directoryPath);
                string filePath = Path.Combine(directoryPath, file_name);
                FileStream fs = new FileStream(filePath, FileMode.Create);
                fileName.CopyTo(fs);

                if (fs != null)
                {
                    //Fill Record
                    //var fillRecord = new Models.Files
                    //{
                    //    fileName = file_name
                    //};
                    file.fileName = file_name;
                    file.filePath = filePath;
                    _context.tbl_files.Add(file);
                    _context.SaveChanges();

                    //ViewBag.Message = "File Uploaded Successfully!";
                    //ViewBag.alertType = "success";

                    TempData["Message"] = "File uploaded successfully!";
                    TempData["alertType"] = "success";
                }
                else
                {
                    //ViewBag.Message = "File Upload Failed!";
                    //ViewBag.alertType = "danger";

                    TempData["Message"] = "File upload failed!";
                    TempData["alertType"] = "danger";
                }

            }
            else
            {
                TempData["Message"] = "Please upload a valid image!";
                TempData["alertType"] = "danger";
            }
            
            var files = _context.tbl_files.ToList();
            return RedirectToAction("Index");
        }
        
    }
}
