using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Client.Pages
{
    public partial class Login
    {
        private async Task OnHandleKeyPress(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                // Submit the form
                await HandleLogin();
            }
        }

        private void OnRemoveError(ChangeEventArgs e)
        {
            this.ShowErrors = false;
            this.Error = string.Empty;
        }
    }
}
