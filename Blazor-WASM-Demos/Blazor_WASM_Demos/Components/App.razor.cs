using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using System.Collections.Generic;
using System.Globalization;
namespace BlazorDemos
{
    public class AppBase : ComponentBase
    {
#if NET8_0
        protected Dictionary<string, string> Assets { get; } = new()
        {
            { "Blazor_Server_Demos_NET10.styles.css", "Blazor_Server_Demos_NET10.styles.css" },
            { "Blazor_Server_Demos_NET11.styles.css", "Blazor_Server_Demos_NET11.styles.css" }
        };
#endif

        protected bool isNET10_0 { get; set; }
        protected bool isNET11_0 { get; set; }
        protected bool isNET8_0 { get; set; }
        protected bool isRELEASE { get; set; }
        protected bool isSTAGING { get; set; }
        protected bool isDEBUG { get; set; }
        protected bool isBuild { get; set; }

        [CascadingParameter]
        public HttpContext? HttpContext { get; set; }

        protected override void OnInitialized()
        {
            var cookieOptions = new CookieOptions
            {
                Secure = true,
                HttpOnly = true
            };

            HttpContext?.Response.Cookies.Append(
    CookieRequestCultureProvider.DefaultCookieName,
    CookieRequestCultureProvider.MakeCookieValue(
        new RequestCulture(
            CultureInfo.CurrentCulture,
            CultureInfo.CurrentUICulture)),
    cookieOptions);

#if NET11_0
            isNET11_0 = true;
#endif
#if NET10_0
            isNET10_0 = true;
#endif
#if NET8_0
        isNET8_0 = true;
#endif
#if DEBUG
            isDEBUG = true;
#endif
#if RELEASE
        isRELEASE = true;
#endif
#if STAGING
            isSTAGING = true;
#endif
#if BUILD_ENV
            isBuild = true;
#endif
        }
    }
}