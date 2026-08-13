import AccountTreeIcon from '@mui/icons-material/AccountTree';
import BadgeIcon from '@mui/icons-material/Badge';
import CategoryIcon from '@mui/icons-material/Category';
import CircleOutlinedIcon from '@mui/icons-material/CircleOutlined';
import HomeIcon from '@mui/icons-material/Home';
import KeyIcon from '@mui/icons-material/Key';
import MenuIcon from '@mui/icons-material/Menu';
import PeopleIcon from '@mui/icons-material/People';
import SecurityIcon from '@mui/icons-material/Security';
import WorkIcon from '@mui/icons-material/Work';
import type { SvgIconComponent } from '@mui/icons-material';

const ICON_MAP: Record<string, SvgIconComponent> = {
  Home: HomeIcon,
  People: PeopleIcon,
  Security: SecurityIcon,
  Key: KeyIcon,
  AccountTree: AccountTreeIcon,
  Category: CategoryIcon,
  Menu: MenuIcon,
  Badge: BadgeIcon,
  Work: WorkIcon,
};

export function resolveNavIcon(iconName?: string | null): SvgIconComponent {
  if (!iconName) {
    return CircleOutlinedIcon;
  }

  return ICON_MAP[iconName] ?? CircleOutlinedIcon;
}
