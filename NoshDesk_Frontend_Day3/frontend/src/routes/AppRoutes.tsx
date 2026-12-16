// src/routes/AppRoutes.tsx
// Phase 8 — adds /suppliers and /suppliers/:supplierId routes.
// Phase 9 — adds /purchase-orders and /goods-receipts routes.
// Phase 10 — adds /integrations routes (providers, product mapping, imported orders, sync logs, notifications).

import { Routes, Route, Navigate } from 'react-router-dom';
import ProtectedRoute from '../components/ProtectedRoute';
import Layout from '../components/Layout';

// Phase 0 pages
import LoginPage from '../pages/LoginPage';
import DashboardPage from '../pages/DashboardPage';

// Phase 1 — Product Master
import CategoriesPage from '../pages/catalog/CategoriesPage';
import BrandsPage from '../pages/catalog/BrandsPage';
import ProductsPage from '../pages/catalog/ProductsPage';
import ProductVariantsPage from '../pages/catalog/ProductVariantsPage';

// NoshDesk Day 1
import ProductRecipePage from '../pages/catalog/ProductRecipePage';
import RawMaterialsPage from '../pages/operations/RawMaterialsPage';
import TerminalsPage from '../pages/setup/TerminalsPage';
import TeamPage from '../pages/setup/TeamPage';

// NoshDesk Day 2
import PurchasesPage from '../pages/operations/PurchasesPage';
import ProductionBatchesPage from '../pages/operations/ProductionBatchesPage';
import AllocationPage from '../pages/operations/AllocationPage';
import CentralStockPage from '../pages/inventory/CentralStockPage';

// NoshDesk Day 3
import NoshDeskPOSPage from '../pages/pos/NoshDeskPOSPage';
import TerminalSessionsPage from '../pages/finance/TerminalSessionsPage';
import ExpensesPage from '../pages/finance/ExpensesPage';
import CreditPage from '../pages/finance/CreditPage';
import NoshDeskDashboardPage from '../pages/dashboard/NoshDeskDashboardPage';
import DailyReportPage from '../pages/reports/DailyReportPage';
import WasteLogPage from '../pages/inventory/WasteLogPage';

// Phase 2 — Inventory
import InventoryDashboardPage from '../pages/inventory/InventoryDashboardPage';
import StockEntryPage from '../pages/inventory/StockEntryPage';
import StockAdjustmentPage from '../pages/inventory/StockAdjustmentPage';
import InventoryLedgerPage from '../pages/inventory/InventoryLedgerPage';
import LowStockPage from '../pages/inventory/LowStockPage';
import CurrentStockPage from '../pages/inventory/CurrentStockPage';
import InventoryValuationPage from '../pages/inventory/InventoryValuationPage';

// Phase 3 — Billing
import POSBillingPage from '../pages/billing/POSBillingPage';

// Phase 4 — Customer Management
import CustomersPage from '../pages/customers/CustomersPage';
import CustomerDetailPage from '../pages/customers/CustomerDetailPage';

// Phase 5 — Returns
import ReturnsDashboardPage from '../pages/returns/ReturnsDashboardPage';
import ProcessReturnPage    from '../pages/returns/ProcessReturnPage';
import ProcessExchangePage  from '../pages/returns/ProcessExchangePage';
import ReturnDetailPage     from '../pages/returns/ReturnDetailPage';
import ReturnHistoryPage    from '../pages/returns/ReturnHistoryPage';

// Phase 6 — Reports & Dashboard
import SalesReportPage       from '../pages/reports/SalesReportPage';
import InventoryReportsPage  from '../pages/reports/InventoryReportsPage';
import StockMovementPage     from '../pages/reports/StockMovementPage';
import ProductAnalyticsPage  from '../pages/reports/ProductAnalyticsPage';
import CustomerAnalyticsPage from '../pages/reports/CustomerAnalyticsPage';

// Phase 7 — GST, Printing, Audit
import GstSettingsPage   from '../pages/gst/GstSettingsPage';
import GstInvoicePage    from '../pages/gst/GstInvoicePage';
import HsnManagementPage from '../pages/hsn/HsnManagementPage';
import AuditLogPage      from '../pages/audit/AuditLogPage';
import ReceiptPrintPage  from '../pages/receipts/ReceiptPrintPage';

// Phase 8 — Supplier Management
import SuppliersPage      from '../pages/suppliers/SuppliersPage';
import SupplierDetailPage from '../pages/suppliers/SupplierDetailPage';

// Phase 9 — Purchase Orders
import PurchaseOrdersPage              from '../pages/purchaseOrders/PurchaseOrdersPage';
import PurchaseOrderFormPage           from '../pages/purchaseOrders/PurchaseOrderFormPage';
import PurchaseOrderDetailPage         from '../pages/purchaseOrders/PurchaseOrderDetailPage';
import PurchaseOrderReconciliationPage from '../pages/purchaseOrders/PurchaseOrderReconciliationPage';
import GoodsReceiptFormPage            from '../pages/purchaseOrders/GoodsReceiptFormPage';
import GoodsReceiptDetailPage          from '../pages/purchaseOrders/GoodsReceiptDetailPage';

// Phase 10 — Commerce Integrations
import IntegrationSettingsPage from '../pages/integrations/IntegrationSettingsPage';
import ProviderConfigurePage   from '../pages/integrations/ProviderConfigurePage';
import ProductMappingPage      from '../pages/integrations/ProductMappingPage';
import ExternalOrdersPage      from '../pages/integrations/ExternalOrdersPage';
import ExternalOrderDetailPage from '../pages/integrations/ExternalOrderDetailPage';
import SyncLogsPage            from '../pages/integrations/SyncLogsPage';
import NotificationQueuePage   from '../pages/integrations/NotificationQueuePage';

export default function AppRoutes() {
  return (
    <Routes>
      {/* Public */}
      <Route path="/login" element={<LoginPage />} />

      {/* Receipt print — no Layout wrapper (bare page for window.print()) */}
      <Route element={<ProtectedRoute />}>
        <Route path="/receipts/:saleId/print" element={<ReceiptPrintPage />} />
      </Route>

      {/* Protected — wrapped in Layout */}
      <Route element={<ProtectedRoute />}>
        <Route element={<Layout />}>
          <Route path="/dashboard" element={<NoshDeskDashboardPage />} />
          {/* Original boutique dashboard kept reachable (not in nav) per Day 3 spec §1:
              "reusable code may stay in the repository." */}
          <Route path="/legacy/boutique-dashboard" element={<DashboardPage />} />

          {/* Phase 1 — Product Master */}
          <Route path="/catalog/categories" element={<CategoriesPage />} />
          <Route path="/catalog/brands" element={<BrandsPage />} />
          <Route path="/catalog/products" element={<ProductsPage />} />
          <Route path="/catalog/products/:productId/variants" element={<ProductVariantsPage />} />
          <Route path="/catalog/products/:productId/recipe" element={<ProductRecipePage />} />

          {/* NoshDesk Day 1 — Business Setup & Operations */}
          <Route path="/setup/terminals" element={<TerminalsPage />} />
          <Route path="/setup/team" element={<TeamPage />} />
          <Route path="/operations/raw-materials" element={<RawMaterialsPage />} />

          {/* NoshDesk Day 2 — Purchasing, Production & Stock */}
          <Route path="/operations/purchases" element={<PurchasesPage />} />
          <Route path="/operations/production" element={<ProductionBatchesPage />} />
          <Route path="/operations/allocation" element={<AllocationPage />} />
          <Route path="/inventory/central-products" element={<CentralStockPage />} />

          {/* NoshDesk Day 3 — POS, Terminal Sessions, Finance, Dashboard, Daily Report */}
          <Route path="/pos" element={<NoshDeskPOSPage />} />
          <Route path="/operations/finance/terminal-sessions" element={<TerminalSessionsPage />} />
          <Route path="/operations/finance/expenses" element={<ExpensesPage />} />
          <Route path="/operations/finance/credit" element={<CreditPage />} />
          <Route path="/operations/inventory/waste-log" element={<WasteLogPage />} />
          <Route path="/reports/daily" element={<DailyReportPage />} />

          {/* Phase 2 — Inventory */}
          <Route path="/inventory" element={<InventoryDashboardPage />} />
          <Route path="/inventory/stock-entry" element={<StockEntryPage />} />
          <Route path="/inventory/adjustment" element={<StockAdjustmentPage />} />
          <Route path="/inventory/ledger" element={<InventoryLedgerPage />} />
          <Route path="/inventory/low-stock" element={<LowStockPage />} />
          <Route path="/inventory/current-stock" element={<CurrentStockPage />} />
          <Route path="/inventory/valuation" element={<InventoryValuationPage />} />

          {/* Phase 3 — Billing */}
          <Route path="/billing/pos" element={<POSBillingPage />} />

          {/* Phase 4 — Customer Management */}
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/customers/:customerId" element={<CustomerDetailPage />} />

          {/* Phase 5 — Returns
              IMPORTANT: static routes before :id to prevent route conflicts. */}
          <Route path="/returns"          element={<ReturnsDashboardPage />} />
          <Route path="/returns/process"  element={<ProcessReturnPage />} />
          <Route path="/returns/exchange" element={<ProcessExchangePage />} />
          <Route path="/returns/history"  element={<ReturnHistoryPage />} />
          <Route path="/returns/:id"      element={<ReturnDetailPage />} />

          {/* Phase 6 — Reports */}
          <Route path="/reports/sales"          element={<SalesReportPage />} />
          <Route path="/reports/inventory"      element={<InventoryReportsPage />} />
          <Route path="/reports/stock-movement" element={<StockMovementPage />} />
          <Route path="/reports/products"       element={<ProductAnalyticsPage />} />
          <Route path="/reports/customers"      element={<CustomerAnalyticsPage />} />

          {/* Phase 7 — GST & Production Readiness */}
          <Route path="/gst/settings"     element={<GstSettingsPage />} />
          <Route path="/gst/hsn"          element={<HsnManagementPage />} />
          <Route path="/invoices/:saleId" element={<GstInvoicePage />} />
          <Route path="/audit-log"        element={<AuditLogPage />} />

          {/* Phase 8 — Supplier Management */}
          <Route path="/suppliers"                element={<SuppliersPage />} />
          <Route path="/suppliers/:supplierId"    element={<SupplierDetailPage />} />

          {/* Phase 9 — Purchase Orders
              IMPORTANT: static routes (/new) before :purchaseOrderId to prevent route conflicts. */}
          <Route path="/purchase-orders"                               element={<PurchaseOrdersPage />} />
          <Route path="/purchase-orders/new"                           element={<PurchaseOrderFormPage />} />
          <Route path="/purchase-orders/:purchaseOrderId"              element={<PurchaseOrderDetailPage />} />
          <Route path="/purchase-orders/:purchaseOrderId/edit"         element={<PurchaseOrderFormPage />} />
          <Route path="/purchase-orders/:purchaseOrderId/receive"      element={<GoodsReceiptFormPage />} />
          <Route path="/purchase-orders/:purchaseOrderId/reconciliation" element={<PurchaseOrderReconciliationPage />} />
          <Route path="/goods-receipts/:goodsReceiptId"                element={<GoodsReceiptDetailPage />} />

          {/* Phase 10 — Commerce Integrations
              IMPORTANT: static routes (/new, /orders, /sync-logs, /notifications) before
              :providerId to prevent route conflicts, same convention as Phase 9 above. */}
          <Route path="/integrations"                          element={<IntegrationSettingsPage />} />
          <Route path="/integrations/new"                      element={<ProviderConfigurePage />} />
          <Route path="/integrations/orders"                   element={<ExternalOrdersPage />} />
          <Route path="/integrations/orders/:externalOrderId"  element={<ExternalOrderDetailPage />} />
          <Route path="/integrations/sync-logs"                element={<SyncLogsPage />} />
          <Route path="/integrations/notifications"            element={<NotificationQueuePage />} />
          <Route path="/integrations/:providerId/configure"    element={<ProviderConfigurePage />} />
          <Route path="/integrations/:providerId/mappings"     element={<ProductMappingPage />} />
        </Route>
      </Route>

      {/* Default redirect */}
      <Route path="/" element={<Navigate to="/dashboard" replace />} />
      <Route path="*" element={<Navigate to="/dashboard" replace />} />
    </Routes>
  );
}
