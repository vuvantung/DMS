import { useEffect, useState } from 'react';
import { useCurrentUser } from '../features/auth/hooks/useAuth';
import { useCompanies } from '../features/organization/hooks/useCompanies';

/**
 * Company filter for list pages.
 * System admin: can pick any company or "all".
 * Company admin: locked to their home company (no "all companies").
 */
export function useCompanyScopeFilter() {
  const currentUser = useCurrentUser();
  const companiesQuery = useCompanies();
  const isSystemAdmin = currentUser.data?.isSystemAdmin === true;
  const homeCompanyId = currentUser.data?.companyId ?? '';

  const [companyFilter, setCompanyFilter] = useState('');

  useEffect(() => {
    if (!isSystemAdmin && homeCompanyId) {
      setCompanyFilter(homeCompanyId);
    }
  }, [isSystemAdmin, homeCompanyId]);

  return {
    isSystemAdmin,
    homeCompanyId,
    companyFilter,
    setCompanyFilter,
    companiesQuery,
    /** Pass to list APIs: undefined = all (system admin only). */
    apiCompanyId: isSystemAdmin
      ? companyFilter || undefined
      : homeCompanyId || undefined,
  };
}
