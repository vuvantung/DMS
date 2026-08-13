import { Route, Routes } from 'react-router-dom';
import { ProtectedRoute } from '../features/auth/components/ProtectedRoute';
import { LoginPage } from '../features/auth/pages/LoginPage';
import { HomePage } from '../features/home/HomePage';
import { FunctionGroupsPage } from '../features/navigation/pages/FunctionGroupsPage';
import { MenusPage } from '../features/navigation/pages/MenusPage';
import { OrganizationPage } from '../features/organization/pages/OrganizationPage';
import { PermissionsPage } from '../features/permissions/pages/PermissionsPage';
import { PositionsPage } from '../features/positions/pages/PositionsPage';
import { ProfilePage } from '../features/profile/pages/ProfilePage';
import { RolesPage } from '../features/roles/pages/RolesPage';
import { UsersPage } from '../features/users/pages/UsersPage';
import { MainLayout } from '../layouts/MainLayout';

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<ProtectedRoute />}>
        <Route element={<MainLayout />}>
          <Route index element={<HomePage />} />
          <Route path="organization" element={<OrganizationPage />} />
          <Route path="positions" element={<PositionsPage />} />
          <Route path="users" element={<UsersPage />} />
          <Route path="profile" element={<ProfilePage />} />
          <Route path="roles" element={<RolesPage />} />
          <Route path="permissions" element={<PermissionsPage />} />
          <Route path="function-groups" element={<FunctionGroupsPage />} />
          <Route path="menus" element={<MenusPage />} />
        </Route>
      </Route>
    </Routes>
  );
}
