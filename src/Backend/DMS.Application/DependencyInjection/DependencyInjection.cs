using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Application.Features.Authentication;
using DMS.Application.Features.Authorization.Actions;
using DMS.Application.Features.Authorization.PermissionEvaluation;
using DMS.Application.Features.Authorization.Permissions;
using DMS.Application.Features.Authorization.RolePermissions;
using DMS.Application.Features.Authorization.Roles;
using DMS.Application.Features.Authorization.UserRoles;
using DMS.Application.Features.Navigation.AuthorizedNavigation;
using DMS.Application.Features.Navigation.FunctionGroups;
using DMS.Application.Features.Navigation.MenuPermissions;
using DMS.Application.Features.Navigation.Menus;
using DMS.Application.Features.Organization.Branches;
using DMS.Application.Features.Organization.Companies;
using DMS.Application.Features.Organization.Departments;
using DMS.Application.Features.Organization.Positions;
using DMS.Application.Features.Profile;
using DMS.Application.Features.Users;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IOrganizationHierarchyValidator, OrganizationHierarchyValidator>();
        services.AddScoped<ICompanyAccessScope, CompanyAccessScope>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IPositionService, PositionService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IActionService, ActionService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IRolePermissionService, RolePermissionService>();
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<IPermissionEvaluator, PermissionEvaluator>();
        services.AddScoped<IFunctionGroupService, FunctionGroupService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IMenuPermissionService, MenuPermissionService>();
        services.AddScoped<INavigationService, NavigationService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}
