using Microsoft.AspNetCore.Components;

namespace Client.Shared
{
    public partial class BaseBlazor
    {
        // Define a reusable RenderFragment for icons
        public RenderFragment UserIcon => builder =>
        {
            builder.OpenComponent<AntDesign.Icon>(0);
            builder.AddAttribute(1, "Type", "user");
            builder.AddAttribute(2, "Alt", "username");
            builder.AddAttribute(3, "Fill", "aqua");
            builder.CloseComponent();
        };

        public RenderFragment KeyIcon => builder =>
        {
            builder.OpenComponent<AntDesign.Icon>(0);
            builder.AddAttribute(1, "Type", "key");
            builder.AddAttribute(2, "Alt", "password");
            builder.AddAttribute(3, "Fill", "aqua");
            builder.CloseComponent();
        };
    }
}
