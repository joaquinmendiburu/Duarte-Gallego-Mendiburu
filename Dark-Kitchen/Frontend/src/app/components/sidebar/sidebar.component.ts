import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MenuItem } from '../../models/menu-item';
import { MENU } from '../../constants/menu';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
})
export class SidebarComponent implements OnInit {
  menuItems: MenuItem[] = [];

  ngOnInit(): void {
    const role = localStorage.getItem('role') ?? '';
    this.menuItems = this.filterByRole(MENU, role);
  }

  toggle(item: MenuItem): void {
    item.expanded = !item.expanded;
  }

  hasSubItems(item: MenuItem): boolean {
    return !!item.subItems?.length;
  }

  private filterByRole(items: MenuItem[], role: string): MenuItem[] {
    return items
      .map(item => {
        const subItems = item.subItems
          ? this.filterByRole(item.subItems, role)
          : undefined;
        const clone: MenuItem = { ...item, subItems };
        const visibleByRole =
          !clone.roles || clone.roles.length === 0 || clone.roles.includes(role);
        const hasVisibleChildren = !!clone.subItems && clone.subItems.length > 0;
        return visibleByRole || hasVisibleChildren ? clone : null;
      })
      .filter((x): x is MenuItem => x !== null);
  }
}
