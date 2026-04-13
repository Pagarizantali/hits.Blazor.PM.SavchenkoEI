using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace BlazorAppFinalProject.Data
{
    public class UserService(IJSRuntime jsRuntime)
    {
        private readonly IJSRuntime _jsRuntime = jsRuntime;

        public int? UserID { get; private set; }

        public event Action? OnChange;

        public async Task LoadUserIDAsync()
        {
            var userIdString = await _jsRuntime.InvokeAsync<string>("cookieHelper.getCookie", "UserID");
            if (int.TryParse(userIdString, out var userId))
            {
                UserID = userId;
                NotifyStateChanged();
            }
            else
            {
                UserID = null;
                NotifyStateChanged();
            }
        }

        public void SetUserID(int userId)
        {
            UserID = userId;
            NotifyStateChanged();
        }

        public async Task SetUserIDAsync(int userId)
        {
            UserID = userId;
            await _jsRuntime.InvokeVoidAsync("cookieHelper.setCookie", "UserID", userId.ToString(), 7);
            NotifyStateChanged();
        }

        public async Task LogoutAsync()
        {
            UserID = null;
            await _jsRuntime.InvokeVoidAsync("cookieHelper.deleteCookie", "UserID");
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
