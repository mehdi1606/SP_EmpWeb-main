using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SP_Emp.Areas.Identity.Pages.Account;

public class ForgotPasswordModel : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool RequestHandled { get; set; }

    public class InputModel
    {
        [Required]
        [Display(Name = "Nom d'utilisateur")]
        public string UserName { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Ici, on pourrait rechercher l'utilisateur et envoyer un email de réinitialisation.
        // Pour l'instant, on affiche simplement un message d'information.
        RequestHandled = true;
        ModelState.Clear();

        return Page();
    }
}


