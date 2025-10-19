using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clarice_Tech_Savvie.Pages
{
    public class IndexModel : PageModel
    {
        // Properties to bind form data
        [BindProperty]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        // Property to display success message
        [TempData]
        public string SuccessMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // This method handles initial page load
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                // In a real application, you would save this data to a database
                // For now, we'll just set a success message

                SuccessMessage = $"Thank you {FirstName} {LastName}! You have successfully registered for our November photography classes. We've sent a confirmation email to {Email}.";

                // Clear the form
                FirstName = string.Empty;
                LastName = string.Empty;
                Email = string.Empty;

                // Since we're using TempData, we need to redirect to preserve the message
                return RedirectToPage();
            }

            // If model state is invalid, return the page with validation errors
            return Page();
        }
    }
}