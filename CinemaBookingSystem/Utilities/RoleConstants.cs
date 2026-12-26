namespace CinemaBookingSystem.Utilities;

public static class RoleConstants
{
    public const string CUSTOMER_ROLE = "Customer";
    public const string EMPLOYEE_ROLE = "Employee";
    public const string SUPERVISOR_ROLE = "Supervisor";
    public const string ADMIN_ROLE = "Admin";
    public const string SUPER_ADMIN_ROLE = "SuperAdmin";

    // Used in [Authorize(Roles = ...)] : any one of these roles is enough
    public const string STAFF_ROLES = SUPER_ADMIN_ROLE + "," + ADMIN_ROLE + "," + SUPERVISOR_ROLE + "," + EMPLOYEE_ROLE;
    public const string MANAGER_ROLES = SUPER_ADMIN_ROLE + "," + ADMIN_ROLE + "," + SUPERVISOR_ROLE;

    public static readonly string[] BuiltIn =
        { SUPER_ADMIN_ROLE, ADMIN_ROLE, SUPERVISOR_ROLE, EMPLOYEE_ROLE, CUSTOMER_ROLE };

    // A user can only manage accounts and roles ranked below their own
    public static int Rank(IEnumerable<string> roles) => roles
        .Select(r => r switch { SUPER_ADMIN_ROLE => 3, ADMIN_ROLE => 2, SUPERVISOR_ROLE => 1, _ => 0 })
        .DefaultIfEmpty(0)
        .Max();
}
