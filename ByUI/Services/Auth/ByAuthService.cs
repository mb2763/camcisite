using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Newtonsoft.Json;
using System.Security.Claims;

namespace ByUI.Services.Auth;
public class LoginDTo {
    public string UserName { get; set; }
    public string Password { get; set; }
}
public class ByAuthService : AuthenticationStateProvider {
    private const string ACCESS_TOKEN_KEY = "by_accesstoken";
    private const string USER_SESSION_KEY = "by_user_session";
    private const string USER_PERMISSIONS_KEY = "by_userpermissions";

    private readonly ProtectedLocalStorage _protectedLocalStorage;
    //    private readonly IHttpContextAccessor _httpContextAccessor;

    public ByAuthService(ProtectedLocalStorage protectedSessionStore) {
        _protectedLocalStorage = protectedSessionStore;
        //_httpContextAccessor = httpContextAccessor;
    }

    //public string IpAddress => _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;

    private UserSession User { get; set; }
    private List<UserPermission> UserPermissionList { get; set; }
    public override async Task<AuthenticationState> GetAuthenticationStateAsync() {
        try {
            UserSession userSession = await GetUserSession();
            List<UserPermission> userPermissions = await GetUserPermission();

            if (userSession != null && userSession.ExpireDate > DateTime.Now)
                return await GenerateAuthenticationState(userSession, userPermissions);
            return await GenerateEmptyAuthenticationState();
        } catch (Exception ex) {
            await LogoutAsync();
            return null;
        }

    }
    public async Task LoginAsync(UserSession user, List<UserPermission> userPermissions) {
        user.ExpireDate = DateTime.Now.AddDays(1);
        await SetUserSession(user);
        await SetUserPermissionSession(userPermissions);
        NotifyAuthenticationStateChanged(GenerateAuthenticationState(user, userPermissions));
    }

    public async Task LogoutAsync() {
        // await SetUserSession(null);
        try {
            RefreshUserSession(null);
            await _protectedLocalStorage.DeleteAsync(USER_SESSION_KEY);
            await _protectedLocalStorage.DeleteAsync(USER_PERMISSIONS_KEY);
            await _protectedLocalStorage.DeleteAsync(ACCESS_TOKEN_KEY);
            NotifyAuthenticationStateChanged(GenerateEmptyAuthenticationState());
        } catch (Exception ex) {

          
        }
        
    }
    private Task<AuthenticationState> GenerateAuthenticationState(UserSession user, List<UserPermission> userPermission) {

        var permission = JsonConvert.SerializeObject(userPermission);
        ClaimsIdentity claimsIdentity = new ClaimsIdentity(new[]
        {
                new Claim(ClaimTypes.Sid, user.id.ToString()), 
                new Claim(ClaimTypes.WindowsAccountName, user.Subesi?.ToString()), 
                new Claim(ClaimTypes.NameIdentifier, user.UserName.ToString()),
                new Claim(ClaimTypes.Name, user.Name.ToString()),
                new Claim(ClaimTypes.Surname,  user.SurName.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString().ToLower()),
                new Claim(ClaimTypes.UserData,permission),
                new Claim(ClaimTypes.Hash,userPermission.ToString()),
            }, "auth");

        ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
        return Task.FromResult(new AuthenticationState(claimsPrincipal));
    }

    public async Task<UserSession> GetUserSession() {
        if (User != null)
            return User;
        // TODO burda localUserJson get yaparken hata alıyor. try catch işi çözmezse buraya tekrardan bakılacak.
        try {
            var localUserJson = await _protectedLocalStorage.GetAsync<string>(USER_SESSION_KEY);
            if (string.IsNullOrEmpty(localUserJson.Value))
                return null;

            return RefreshUserSession(JsonConvert.DeserializeObject<UserSession>(localUserJson.Value));
        } catch (Exception ex) {
            await LogoutAsync();
            return null;
        }
    }
    public async Task<List<UserPermission>> GetUserPermission() {
        if (UserPermissionList != null)
            return UserPermissionList;
        try {
            var localUserPermissionJson = await _protectedLocalStorage.GetAsync<string>(USER_PERMISSIONS_KEY);

            if (string.IsNullOrEmpty(localUserPermissionJson.Value))
                return null;

            return RefreshUserPermissionSession(JsonConvert.DeserializeObject<List<UserPermission>>(localUserPermissionJson.Value));
        } catch (Exception ex) {
            await LogoutAsync();
            return null;
        }
    }
    private async Task SetUserSession(UserSession user) {
        RefreshUserSession(user);
        await _protectedLocalStorage.SetAsync(USER_SESSION_KEY, JsonConvert.SerializeObject(user));
    }

    private async Task SetUserPermissionSession(List<UserPermission> userPermissions) {
        RefreshUserPermissionSession(userPermissions);
        await _protectedLocalStorage.SetAsync(USER_PERMISSIONS_KEY, JsonConvert.SerializeObject(userPermissions));
    }

    private UserSession RefreshUserSession(UserSession user) => User = user;
    private List<UserPermission> RefreshUserPermissionSession(List<UserPermission> userPermission) => UserPermissionList = userPermission;


    private Task<AuthenticationState> GenerateEmptyAuthenticationState() => Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
}
public class UserPermission {
    public string Turu { get; set; }
    public string Id { get; set; }
    public string PerId { get; set; }
    public string Modul { get; set; }
    public string Grup { get; set; }
    public string Kodu { get; set; }
    public bool Kontrol { get; set; }
    public string Deger1 { get; set; }
    public string Deger2 { get; set; }
    public string Deger3 { get; set; }
}
public class UserSession {
    public string id { get; set; }
    public string UserName { get; set; }
    public string Name { get; set; }
    public string SurName { get; set; } 
    public string Role { get; set; }
    public DateTime ExpireDate { get; set; }  
    public string Subesi { get; set; }
    

    //public string Password { get; set;}
    //public string Email { get; set;}


}