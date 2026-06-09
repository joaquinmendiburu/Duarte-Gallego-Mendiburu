export interface MenuItem {
  label: string;
  link?: string;
  icon?: string;
  roles?: string[];
  subItems?: MenuItem[];
  expanded?: boolean;
  isTitle?: boolean;
}
