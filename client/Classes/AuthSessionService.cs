using Microsoft.JSInterop;

public class AuthSessionService
{
    private readonly IJSRuntime _js;

    public AuthSessionService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task SaveSessionAsync(int userId, string secretKey, int role, string fio)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", "userId", userId.ToString());
        await _js.InvokeVoidAsync("localStorage.setItem", "secretKey", secretKey);
        await _js.InvokeVoidAsync("localStorage.setItem", "role", role.ToString());
        await _js.InvokeVoidAsync("localStorage.setItem", "fio", fio);
    }

    public async Task<(int? UserId, string? SecretKey, int? Role, string? FIO)> GetSessionAsync()
    {
        var idStr = await _js.InvokeAsync<string?>("localStorage.getItem", "userId");
        var secretKey = await _js.InvokeAsync<string?>("localStorage.getItem", "secretKey");
        var roleStr = await _js.InvokeAsync<string?>("localStorage.getItem", "role");
        var fio = await _js.InvokeAsync<string?>("localStorage.getItem", "fio");

        if (int.TryParse(idStr, out int userId) && !string.IsNullOrEmpty(secretKey))
        {
            int? role = int.TryParse(roleStr, out int r) ? r : null;
            return (userId, secretKey, role, fio);
        }
        return (null, null, null, null);
    }



    public async Task ClearSessionAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", "userId");
        await _js.InvokeVoidAsync("localStorage.removeItem", "secretKey");
        await _js.InvokeVoidAsync("localStorage.removeItem", "role");
        await _js.InvokeVoidAsync("localStorage.removeItem", "fio");
        await _js.InvokeVoidAsync("localStorage.removeItem", "scanner_cabinet_id");
    }
}
