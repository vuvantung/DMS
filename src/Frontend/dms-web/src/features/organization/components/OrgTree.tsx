import AddIcon from '@mui/icons-material/Add';
import RemoveIcon from '@mui/icons-material/Remove';
import BusinessIcon from '@mui/icons-material/Business';
import AccountTreeIcon from '@mui/icons-material/AccountTree';
import GroupsIcon from '@mui/icons-material/Groups';
import {
  Box,
  CircularProgress,
  Collapse,
  List,
  ListItemButton,
  Typography,
} from '@mui/material';
import { useEffect, useMemo, useState, type MouseEvent, type ReactNode } from 'react';
import { useBranches } from '../hooks/useBranches';
import { useCompanies } from '../hooks/useCompanies';
import { useDepartments } from '../hooks/useDepartments';
import type {
  Branch,
  Company,
  Department,
  OrgSelection,
} from '../types/organization.types';

type OrgTreeProps = {
  selection: OrgSelection | null;
  onSelect: (selection: OrgSelection) => void;
};

function nodeKey(type: string, id: string) {
  return `${type}:${id}`;
}

function TreeExpandToggle({
  hasChildren,
  open,
  onToggle,
}: {
  hasChildren: boolean;
  open: boolean;
  onToggle: () => void;
}) {
  if (!hasChildren) {
    return <Box sx={{ width: 16, height: 16, flexShrink: 0 }} />;
  }

  return (
    <Box
      component="button"
      type="button"
      aria-label={open ? 'Collapse' : 'Expand'}
      onClick={(event: MouseEvent<HTMLButtonElement>) => {
        event.stopPropagation();
        onToggle();
      }}
      sx={{
        width: 16,
        height: 16,
        flexShrink: 0,
        p: 0,
        m: 0,
        display: 'inline-flex',
        alignItems: 'center',
        justifyContent: 'center',
        border: '1px solid',
        borderColor: 'divider',
        borderRadius: '2px',
        bgcolor: 'background.paper',
        color: 'text.secondary',
        cursor: 'pointer',
        lineHeight: 1,
        '&:hover': {
          bgcolor: 'action.hover',
          borderColor: 'text.disabled',
        },
      }}
    >
      {open ? (
        <RemoveIcon sx={{ fontSize: 11 }} />
      ) : (
        <AddIcon sx={{ fontSize: 11 }} />
      )}
    </Box>
  );
}

function TreeRow({
  selected,
  onSelect,
  hasChildren,
  open,
  onToggle,
  icon,
  label,
}: {
  selected: boolean;
  onSelect: () => void;
  hasChildren: boolean;
  open: boolean;
  onToggle: () => void;
  icon: ReactNode;
  label: string;
}) {
  return (
    <ListItemButton
      selected={selected}
      dense
      disableGutters
      onClick={() => {
        onSelect();
        if (hasChildren && !open) {
          onToggle();
        }
      }}
      sx={{
        minHeight: 26,
        py: 0.15,
        px: 0.5,
        gap: 0.75,
        borderRadius: 0.75,
        '&.Mui-selected': {
          bgcolor: 'action.selected',
        },
        '&.Mui-selected:hover': {
          bgcolor: 'action.selected',
        },
      }}
    >
      <TreeExpandToggle
        hasChildren={hasChildren}
        open={open}
        onToggle={onToggle}
      />
      <Box
        sx={{
          display: 'inline-flex',
          color: 'text.secondary',
          width: 18,
          height: 18,
          flexShrink: 0,
          alignItems: 'center',
          justifyContent: 'center',
          '& .MuiSvgIcon-root': { fontSize: 16 },
        }}
      >
        {icon}
      </Box>
      <Typography
        variant="body2"
        noWrap
        sx={{
          flex: 1,
          minWidth: 0,
          fontWeight: selected ? 600 : 400,
          lineHeight: 1.35,
        }}
      >
        {label}
      </Typography>
    </ListItemButton>
  );
}

export function OrgTree({ selection, onSelect }: OrgTreeProps) {
  const companiesQuery = useCompanies();
  const branchesQuery = useBranches();
  const departmentsQuery = useDepartments();

  const [expanded, setExpanded] = useState<Set<string>>(new Set());
  const [initializedExpand, setInitializedExpand] = useState(false);

  const branchesByCompany = useMemo(() => {
    const map = new Map<string, Branch[]>();
    for (const branch of branchesQuery.data ?? []) {
      const list = map.get(branch.companyId) ?? [];
      list.push(branch);
      map.set(branch.companyId, list);
    }
    for (const list of map.values()) {
      list.sort((a, b) => a.sortOrder - b.sortOrder || a.code.localeCompare(b.code));
    }
    return map;
  }, [branchesQuery.data]);

  const departmentsByBranch = useMemo(() => {
    const map = new Map<string, Department[]>();
    for (const department of departmentsQuery.data ?? []) {
      const list = map.get(department.branchId) ?? [];
      list.push(department);
      map.set(department.branchId, list);
    }
    for (const list of map.values()) {
      list.sort((a, b) => a.sortOrder - b.sortOrder || a.code.localeCompare(b.code));
    }
    return map;
  }, [departmentsQuery.data]);

  useEffect(() => {
    if (
      initializedExpand ||
      companiesQuery.isLoading ||
      branchesQuery.isLoading ||
      !companiesQuery.data
    ) {
      return;
    }

    const next = new Set<string>();
    for (const company of companiesQuery.data) {
      if ((branchesByCompany.get(company.id) ?? []).length > 0) {
        next.add(nodeKey('company', company.id));
      }
    }
    setExpanded(next);
    setInitializedExpand(true);
  }, [
    initializedExpand,
    companiesQuery.isLoading,
    branchesQuery.isLoading,
    companiesQuery.data,
    branchesByCompany,
  ]);

  useEffect(() => {
    if (!selection) {
      return;
    }

    setExpanded((prev) => {
      const next = new Set(prev);
      if (selection.companyId) {
        next.add(nodeKey('company', selection.companyId));
      }
      if (selection.branchId) {
        next.add(nodeKey('branch', selection.branchId));
      }
      return next;
    });
  }, [selection]);

  const isLoading =
    companiesQuery.isLoading ||
    branchesQuery.isLoading ||
    departmentsQuery.isLoading;

  const error =
    companiesQuery.error ??
    branchesQuery.error ??
    departmentsQuery.error;

  const toggle = (key: string) => {
    setExpanded((prev) => {
      const next = new Set(prev);
      if (next.has(key)) {
        next.delete(key);
      } else {
        next.add(key);
      }
      return next;
    });
  };

  const isSelected = (type: OrgSelection['type'], id: string) =>
    selection?.type === type && selection.id === id;

  if (isLoading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
        <CircularProgress size={28} />
      </Box>
    );
  }

  if (error) {
    return (
      <Typography color="error" sx={{ p: 2 }}>
        {(error as Error).message}
      </Typography>
    );
  }

  const companies = companiesQuery.data ?? [];

  if (companies.length === 0) {
    return (
      <Typography color="text.secondary" sx={{ p: 2 }}>
        No companies yet. Add a company to get started.
      </Typography>
    );
  }

  return (
    <List
      dense
      disablePadding
      sx={{
        px: 0.75,
        py: 0.5,
        '& .MuiCollapse-root .MuiList-root': {
          pl: 1.75,
        },
      }}
    >
      {companies.map((company) => (
        <CompanyNode
          key={company.id}
          company={company}
          branches={branchesByCompany.get(company.id) ?? []}
          departmentsByBranch={departmentsByBranch}
          expanded={expanded}
          toggle={toggle}
          isSelected={isSelected}
          onSelect={onSelect}
        />
      ))}
    </List>
  );
}

type CompanyNodeProps = {
  company: Company;
  branches: Branch[];
  departmentsByBranch: Map<string, Department[]>;
  expanded: Set<string>;
  toggle: (key: string) => void;
  isSelected: (type: OrgSelection['type'], id: string) => boolean;
  onSelect: (selection: OrgSelection) => void;
};

function CompanyNode({
  company,
  branches,
  departmentsByBranch,
  expanded,
  toggle,
  isSelected,
  onSelect,
}: CompanyNodeProps) {
  const key = nodeKey('company', company.id);
  const open = expanded.has(key);
  const hasChildren = branches.length > 0;

  return (
    <>
      <TreeRow
        selected={isSelected('company', company.id)}
        onSelect={() =>
          onSelect({
            type: 'company',
            id: company.id,
            companyId: company.id,
          })
        }
        hasChildren={hasChildren}
        open={open}
        onToggle={() => toggle(key)}
        icon={<BusinessIcon fontSize="small" />}
        label={company.name}
      />
      <Collapse in={open && hasChildren} timeout="auto" unmountOnExit>
        <List dense disablePadding>
          {branches.map((branch) => (
            <BranchNode
              key={branch.id}
              branch={branch}
              companyId={company.id}
              departments={departmentsByBranch.get(branch.id) ?? []}
              expanded={expanded}
              toggle={toggle}
              isSelected={isSelected}
              onSelect={onSelect}
            />
          ))}
        </List>
      </Collapse>
    </>
  );
}

type BranchNodeProps = {
  branch: Branch;
  companyId: string;
  departments: Department[];
  expanded: Set<string>;
  toggle: (key: string) => void;
  isSelected: (type: OrgSelection['type'], id: string) => boolean;
  onSelect: (selection: OrgSelection) => void;
};

function BranchNode({
  branch,
  companyId,
  departments,
  expanded,
  toggle,
  isSelected,
  onSelect,
}: BranchNodeProps) {
  const key = nodeKey('branch', branch.id);
  const open = expanded.has(key);
  const hasChildren = departments.length > 0;

  return (
    <>
      <TreeRow
        selected={isSelected('branch', branch.id)}
        onSelect={() =>
          onSelect({
            type: 'branch',
            id: branch.id,
            companyId,
            branchId: branch.id,
          })
        }
        hasChildren={hasChildren}
        open={open}
        onToggle={() => toggle(key)}
        icon={<AccountTreeIcon fontSize="small" />}
        label={branch.name}
      />
      <Collapse in={open && hasChildren} timeout="auto" unmountOnExit>
        <List dense disablePadding>
          {departments.map((department) => {
            const deptKey = nodeKey('department', department.id);
            return (
              <TreeRow
                key={department.id}
                selected={isSelected('department', department.id)}
                onSelect={() =>
                  onSelect({
                    type: 'department',
                    id: department.id,
                    companyId,
                    branchId: branch.id,
                    departmentId: department.id,
                  })
                }
                hasChildren={false}
                open={expanded.has(deptKey)}
                onToggle={() => toggle(deptKey)}
                icon={<GroupsIcon fontSize="small" />}
                label={department.name}
              />
            );
          })}
        </List>
      </Collapse>
    </>
  );
}
