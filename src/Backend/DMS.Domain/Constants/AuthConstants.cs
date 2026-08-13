namespace DMS.Domain.Constants;

public static class AuthClaimTypes
{
    public const string SessionId = "dms_session_id";
    public const string CompanyId = "dms_company_id";
    public const string Username = "dms_username";
    public const string IsSystemAdmin = "dms_is_system_admin";
}

public static class AuthConstants
{
    public const string CookieName = "dms_auth";
    public const string AntiforgeryHeaderName = "X-XSRF-TOKEN";
    public const string AntiforgeryCookieName = "dms_xsrf";
}
