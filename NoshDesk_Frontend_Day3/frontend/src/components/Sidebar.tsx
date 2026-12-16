// NoshDesk Day 3 — UX Conversion (spec §1-2)
// Restructured to match the exact nav groups from the NoshDesk Board Training reference:
// Dashboard / Point of Sale / Business Setup / Operations (Finance, Inventory,
// Production & Stock) / Reports. Sidebar itself uses a dark green/near-black green
// treatment per spec §2 ("functional resemblance, not pixel-perfect cloning") — the rest
// of the app's existing purple --rs-primary buttons/accents are left as-is rather than
// re-theming the whole design-token system, which would be a much larger, riskier change
// than this 3-day MVP calls for; documented as a known simplification.
//
// Hidden per Day 1/3 spec (not deleted — routes/pages are commented out in AppRoutes.tsx,
// not removed): Brands, boutique fashion-variant terminology, commerce integrations, HSN
// screens, Shopify/WooCommerce, product analytics screens that don't fit NoshDesk.

import { NavLink } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';

const SIDEBAR_BG = '#0F2E1D';       // near-black green
const SIDEBAR_BG_ACTIVE = '#1B4630'; // lighter green for active row
const SIDEBAR_TEXT = '#D7E8DD';      // light green-white body text
const SIDEBAR_TEXT_ACTIVE = '#FFFFFF';
const SIDEBAR_LABEL = '#7FA98E';     // muted green section labels
const SIDEBAR_BORDER = '#1B4630';

export default function Sidebar() {
  const { user } = useAuth();

  // NoshDesk role hierarchy: SuperAdmin > Board > Owner > Manager > Salesperson.
  const isOwnerOrAbove =
    user?.role === 'Board' || user?.role === 'Owner' || user?.role === 'SuperAdmin';

  const isManagerOrAbove =
    isOwnerOrAbove || user?.role === 'Manager';

  const getLinkStyle = (isActive: boolean): React.CSSProperties => ({
    display: 'block',
    padding: '8px 12px',
    borderRadius: '6px',
    textDecoration: 'none',
    fontSize: '14px',
    color: isActive ? SIDEBAR_TEXT_ACTIVE : SIDEBAR_TEXT,
    backgroundColor: isActive ? SIDEBAR_BG_ACTIVE : 'transparent',
    fontWeight: isActive ? 600 : 400,
    marginBottom: '2px',
  });

  const sectionLabel = (marginTop = '16px'): React.CSSProperties => ({
    fontSize: '11px',
    fontWeight: '600',
    color: SIDEBAR_LABEL,
    textTransform: 'uppercase',
    letterSpacing: '0.04em',
    padding: '0 12px',
    margin: `${marginTop} 0 8px 0`,
  });

  const subGroupLabel = (): React.CSSProperties => ({
    fontSize: '10px',
    fontWeight: '600',
    color: SIDEBAR_LABEL,
    textTransform: 'uppercase',
    letterSpacing: '0.03em',
    padding: '0 12px',
    margin: '10px 0 4px 0',
    opacity: 0.75,
  });

  return (
    <div
      style={{
        display: 'flex',
        flexDirection: 'column',
        height: '100%',
        width: '256px',
        backgroundColor: SIDEBAR_BG,
      }}
    >
      {/* Brand */}
      <div style={{ padding: '20px 24px', borderBottom: `1px solid ${SIDEBAR_BORDER}` }}>
        <h1 style={{ fontSize: '18px', fontWeight: 'bold', color: '#FFFFFF', margin: 0 }}>
          🥜 NoshDesk
        </h1>
        <p style={{ fontSize: '12px', color: SIDEBAR_LABEL, margin: '4px 0 0 0' }}>
          NuttyNosh · Business Operations
        </p>
      </div>

      {/* Nav */}
      <nav style={{ flex: 1, padding: '16px', overflowY: 'auto' }}>
        {isManagerOrAbove && (
          <NavLink to="/dashboard" style={({ isActive }) => getLinkStyle(isActive)}>
            📊 Dashboard
          </NavLink>
        )}
        <NavLink to="/pos" style={({ isActive }) => getLinkStyle(isActive)}>
          🧾 Point of Sale
        </NavLink>

        <p style={sectionLabel()}>Business Setup</p>
        <NavLink to="/catalog/products" style={({ isActive }) => getLinkStyle(isActive)}>
          📦 Products
        </NavLink>
        {isOwnerOrAbove && (
          <NavLink to="/setup/terminals" style={({ isActive }) => getLinkStyle(isActive)}>
            🏬 Sales Terminals
          </NavLink>
        )}
        {isManagerOrAbove && (
          <NavLink to="/setup/team" style={({ isActive }) => getLinkStyle(isActive)}>
            👥 Team
          </NavLink>
        )}
        {isOwnerOrAbove && (
          <NavLink to="/gst/settings" style={({ isActive }) => getLinkStyle(isActive)}>
            ⚙️ Settings
          </NavLink>
        )}

        <p style={sectionLabel()}>Operations</p>

        <p style={subGroupLabel()}>Finance</p>
        <NavLink to="/operations/finance/terminal-sessions" style={({ isActive }) => getLinkStyle(isActive)}>
          🗓️ Terminal Sessions
        </NavLink>
        {isManagerOrAbove && (
          <NavLink to="/operations/purchases" style={({ isActive }) => getLinkStyle(isActive)}>
            🧾 Purchases
          </NavLink>
        )}
        {isManagerOrAbove && (
          <NavLink to="/operations/finance/expenses" style={({ isActive }) => getLinkStyle(isActive)}>
            💸 Operating Expenses
          </NavLink>
        )}
        {isManagerOrAbove && (
          <NavLink to="/operations/finance/credit" style={({ isActive }) => getLinkStyle(isActive)}>
            🤝 Credit
          </NavLink>
        )}

        <p style={subGroupLabel()}>Inventory</p>
        <NavLink to="/operations/raw-materials" style={({ isActive }) => getLinkStyle(isActive)}>
          🌰 Raw Materials
        </NavLink>
        <NavLink to="/inventory/central-products" style={({ isActive }) => getLinkStyle(isActive)}>
          🏭 Products
        </NavLink>
        <NavLink to="/operations/inventory/waste-log" style={({ isActive }) => getLinkStyle(isActive)}>
          🗑️ Waste Log
        </NavLink>
        <NavLink to="/inventory/ledger" style={({ isActive }) => getLinkStyle(isActive)}>
          📒 Stock Ledger
        </NavLink>
        <NavLink to="/inventory/low-stock" style={({ isActive }) => getLinkStyle(isActive)}>
          ⚠️ Low Stock
        </NavLink>

        {isManagerOrAbove && (
          <>
            <p style={subGroupLabel()}>Production &amp; Stock</p>
            <NavLink to="/operations/production" style={({ isActive }) => getLinkStyle(isActive)}>
              🏗️ Production
            </NavLink>
            <NavLink to="/operations/allocation" style={({ isActive }) => getLinkStyle(isActive)}>
              🔀 Allocation
            </NavLink>
          </>
        )}

        <p style={sectionLabel()}>Reports</p>
        {isManagerOrAbove && (
          <NavLink to="/reports/daily" style={({ isActive }) => getLinkStyle(isActive)}>
            📈 Daily Report
          </NavLink>
        )}

        {isOwnerOrAbove && (
          <>
            <p style={sectionLabel()}>Administration</p>
            <NavLink to="/audit-log" style={({ isActive }) => getLinkStyle(isActive)}>
              📋 Audit Log
            </NavLink>
          </>
        )}
      </nav>

      {/* Footer */}
      <div style={{ padding: '12px 16px', borderTop: `1px solid ${SIDEBAR_BORDER}` }}>
        <p style={{ fontSize: '11px', color: SIDEBAR_LABEL, margin: 0, textAlign: 'center' }}>
          NoshDesk BOS · Day 3 MVP
        </p>
      </div>
    </div>
  );
}
