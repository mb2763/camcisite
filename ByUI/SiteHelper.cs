using By.Entities.Models;
using ByUI.Services.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace ByUI;

public static class SiteHelper {

    public static async Task<UserBilgiModel> GetUserBilgi(this AuthenticationStateProvider AuthState, string gonderen = "") {
        UserBilgiModel usr = new();
        var authSrv = (ByAuthService)AuthState;
        var auth = await authSrv.GetAuthenticationStateAsync();
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = null;
            string? data2 = null;
            data = auth?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (data != null) {
                usr.GirisYapildi = 1;
                usr.UserName = data.ToString().Trim();
                }
            data = auth?.User?.FindFirstValue(ClaimTypes.Name);
            data2 = auth?.User?.FindFirstValue(ClaimTypes.Surname);
            usr.AdiSoyadi = (data == null ? "" : data.ToString().Trim()) + " " + (data2 == null ? "" : data2.ToString().Trim());

            data = auth?.User?.FindFirstValue(ClaimTypes.Role);
            usr.RoluString = data == null ? "" : data.ToString().Trim();
            data = auth?.User?.FindFirstValue(ClaimTypes.PrimarySid);
            usr.FirmaId = data == null ? "" : data.ToString().Trim();
            data = auth?.User?.FindFirstValue(ClaimTypes.GivenName);
            usr.FirmaAdi = data == null ? "" : data.ToString().Trim();
            data = auth?.User?.FindFirstValue(ClaimTypes.MobilePhone);
            if (data?.ToString().Trim() == "1") {
                usr.MobilKullanici = 1;
                } else {
                usr.MobilKullanici = 0;
                }
            }
        return usr;
        }
    public static async Task<string> GetSubesi(this AuthenticationStateProvider AuthState) {
        var authSrv = (ByAuthService)AuthState;
        var auth = await authSrv.GetAuthenticationStateAsync();
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = auth?.User?.FindFirstValue(ClaimTypes.WindowsAccountName);
            return data == null ? "" : data;
        }
        return "";
    }
    
    public static async Task<string> GetUserName(this AuthenticationStateProvider AuthState) {
        var authSrv = (ByAuthService)AuthState;
        var auth = await authSrv.GetAuthenticationStateAsync();
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = auth?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return data == null ? "" : data.ToString().Trim();
        }
        return "";
    }
    public static async Task<string> GetAdiSoyadi(this AuthenticationStateProvider AuthState) {

        var authSrv = (ByAuthService)AuthState;
        var auth = await authSrv.GetAuthenticationStateAsync();
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = auth?.User?.FindFirstValue(ClaimTypes.Name);
            string? data2 = auth?.User?.FindFirstValue(ClaimTypes.Surname);
            return (data == null ? "" : data.ToString().Trim()) + " " + (data2 == null ? "" : data2.ToString().Trim());
        }
        return "";
    }
    public static async Task<RolTuru> GetRole(this AuthenticationStateProvider AuthState) {

        var authSrv = (ByAuthService)AuthState;
        var auth = await authSrv.GetAuthenticationStateAsync();
        RolTuru Rolu = RolTuru.yok;
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            var _role = auth.User.FindFirstValue(ClaimTypes.Role);
            if (_role != null) Rolu = Enum.Parse<RolTuru>(_role);
            return Rolu;
        }
        return Rolu;
    }
    public static async Task<string> GetRoleString(this AuthenticationStateProvider AuthState) {

        var authSrv = (ByAuthService)AuthState;
        var auth = await authSrv.GetAuthenticationStateAsync();
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            var data = auth.User.FindFirstValue(ClaimTypes.Role);
            return data == null ? "" : data.ToString().Trim();
        }
        return "";
    }

    public static async Task LoginAsync(this AuthenticationStateProvider AuthState, UserSession userSession, List<UserPermission> permissions) {
        var authSrv = (ByAuthService)AuthState;
        await authSrv.LoginAsync(userSession, permissions);
    }

    public static async Task LogoutAsync(this AuthenticationStateProvider AuthState) {

        var authSrv = (ByAuthService)AuthState;
        await authSrv.LogoutAsync();

    }


     

    public static async Task<string> GetSubesi(this Task<AuthenticationState> AuthTask) {
        var auth = await AuthTask;
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = auth?.User?.FindFirstValue(ClaimTypes.WindowsAccountName);
            return data == null ? "" : data;
        }
        return "";
    }
     
    public static async Task<string> GetUserName(this Task<AuthenticationState> AuthTask) {
        var auth = await AuthTask;
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = auth?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return data == null ? "" : data;
        }
        return "";
    }
    public static async Task<string> GetAdiSoyadi(this Task<AuthenticationState> AuthTask) {
        var auth = await AuthTask;
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            string? data = auth?.User?.FindFirstValue(ClaimTypes.Name);
            string? data2 = auth?.User?.FindFirstValue(ClaimTypes.Surname);
            return (data == null ? "" : data.ToString().Trim()) + " " + (data2 == null ? "" : data2.ToString().Trim());
        }
        return "";
    }
    public static async Task<RolTuru> GetRole(this Task<AuthenticationState> AuthTask) {

        var auth = await AuthTask;
        RolTuru Rolu = RolTuru.yok;
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            var _role = auth.User.FindFirstValue(ClaimTypes.Role);
            if (_role != null) Rolu = Enum.Parse<RolTuru>(_role);
            return Rolu;
        }
        return Rolu;
    }
    public static async Task<string> GetRoleString(this Task<AuthenticationState> AuthTask) {
        var auth = await AuthTask;
        if (auth.User.Identity != null && auth.User.Identity.IsAuthenticated) {
            var data = auth.User.FindFirstValue(ClaimTypes.Role);
            return data == null ? "" : data.ToString().Trim();
        }
        return "";
    }



}
