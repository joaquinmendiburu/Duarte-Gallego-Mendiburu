export interface MenuItem {
  label: string;
  link?: string;
  roles?: string[];
  subItems?: MenuItem[];
  expanded?: boolean;
  isTitle?: boolean;
}
