using BtkAkademi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BtkAkademi.Controllers
{
    public class CourseController : Controller  // Controller "using Microsoft.AspNetCore.Mvc;" ihtiyaç duyar
    {
        public IActionResult Index() // Index metodu sayfa yüklendiğinde çalışır.
        {
            var model = Repository.Applications; //Repository classındaki Applications özelliği çağrılır. 
            return View(model); // model view e gönderilir.
        }
        public IActionResult Apply()  // get için geçerli metot 
        {
            return View();
        }
        [HttpPost] //post için attribute
        [ValidateAntiForgeryToken] // ASP.NET MVC ve ASP.NET Core’da güvenlik amacıyla kullanılan bir özelliktir.Amacı, Cross-Site Request Forgery (CSRF) adı verilen bir web saldırısını önlemektir.
        public IActionResult Apply([FromForm]Candidate model)  // Candidate model parametresi post için geçerli bir metod,"using BtkAkademi.Models;" ihtiyaç duyar 
        {
            if (Repository.Applications.Any(c => c.Email.Equals(model.Email)))// başvuru yapan kişinin emaili ile daha önce başvuru yapan kişilerin emaillerini karşılaştırılır. 
            {
                ModelState.AddModelError("", "There is already an applicaiton from this email adress."); // aynı email ile başvuru yapılırısa hata mesajı gösterilir.
            }
            if (ModelState.IsValid)// model doğrulama  veriler doğru girilirse
                {
                    Repository.Add(model); //Repository classındaki Add metodu çağrılır
                    return View("Feedback", model); // anasayfaya yönlendirme 
                }
                else
                {
                    return View(); // veriler doğru girilmediğinde başvuru formuna geri döner
                }
            
        }
    }
}