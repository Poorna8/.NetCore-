using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorIntro.Pages
{
    public class Demo1Model : PageModel
    {

        //property bound to  the message
        public string Message { get; set; } = "Hello, Razor Pages!";

        public string? Name { get; set; } = "John Doe";

        public void OnGet() //hanfler method for GET requests
        {
            // You can modify the Message property here if needed
            // For example, you could set it based on some logic or input
             Message = "This was set in ONGet() method.";

        }
        public void OnPost()
        {
            Message = "This was set in onPost() method.";
        }


        
    }
}
