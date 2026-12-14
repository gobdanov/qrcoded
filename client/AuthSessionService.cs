using Microsoft.JSInterop;

public class AuthSessionService
{
    private readonly IJSRuntime _js;

    public AuthSessionService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task SaveSessionAsync(int userId, string secretKey)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", "userId", userId.ToString());
        await _js.InvokeVoidAsync("localStorage.setItem", "secretKey", secretKey);
    }

    public async Task<(int? UserId, string? SecretKey)> GetSessionAsync()
    {
        var idStr = await _js.InvokeAsync<string?>("localStorage.getItem", "userId");
        var secretKey = await _js.InvokeAsync<string?>("localStorage.getItem", "secretKey");

        if (int.TryParse(idStr, out int userId) && !string.IsNullOrEmpty(secretKey))
        {
            return (userId, secretKey);
        }
        return (null, null);
    }

    public async Task ClearSessionAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", "userId");
        await _js.InvokeVoidAsync("localStorage.removeItem", "secretKey");
    }
}
