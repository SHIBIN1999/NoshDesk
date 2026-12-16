# NoshDesk — Known MVP Gaps (post Day 3)

Per the Day 3 spec's own framing: these are **not failures** — they're documented,
deliberate scope decisions for a 3-day MVP, distinct from the "Explicitly Deferred"
list already in the spec (task manager, Board approval engine, etc., which this
document doesn't repeat).

---

## 1. Offline / PWA — not attempted

**Spec position:** "If reliable offline sale queue + idempotent sync can be implemented
safely using the available time: implement it and prove it. If it cannot be implemented
safely in Day 3: document it as a Known MVP Gap. A truthful MVP is better than an
unreliable offline implementation."

**What happened:** given the size of the rest of Day 3 (a full parallel POS sale engine,
cash sessions, credit, expenses, role-gated reporting), there was no safe way to also
build and prove exactly-once offline sync without risking the correctness of everything
else. No PWA shell, no offline queue, no "synced" indicator exists in this build — and
critically, **the UI does not display any false "all synced" state**, per the spec's own
warning against misleading sync UX.

**Recommendation:** first engineering item after the Prem walkthrough, exactly as the
spec suggests. The core requirement — a locally-queued sale, a visible unsynced count, a
single reconnect-and-upload, server-side idempotency so a retried sale never double-books
stock — is a genuinely hard distributed-systems problem and deserves dedicated time
rather than being squeezed into the same phase as everything else.

---

## 2. PIN login — fallback used, not the preferred implementation

**Spec position:** "Preferred: NoshDesk 4-digit PIN keypad login... Acceptable fallback:
keep secure BoutiquePOS authentication internally, but create a demo PIN login flow
mapped to the seeded tenant/users."

**What happened:** the existing, working BoutiquePOS email/password + JWT login was kept
as-is. `User.PinHash` has existed in the schema since Day 1 specifically so a PIN flow
could be added without another migration, but the actual PIN keypad screen and PIN-based
auth endpoint were not built this round.

**Why:** every other spec item in Day 3 touches the transaction engine directly (money,
stock, cash reconciliation); a login screen change is comparatively low-risk but was
deprioritized in favor of the higher-stakes items given the time available. The spec's
own fallback clause explicitly permits this.

**Recommendation:** straightforward to add later — the schema is ready, and it's an
additive, low-risk change (a new controller endpoint + a keypad component) rather than a
change to anything already working.

---

## 3. Multi-batch sale lines record one primary batch, not a full split

**What happened:** if a single sale line's quantity is satisfied by stock spread across
more than one `ProductionBatch` (only possible if that product's terminal stock came from
two or more separate Allocation events), `SaleItem.ProductionBatchId` is set to the first
batch touched. The **Inventory Ledger still writes one fully accurate row per batch
actually consumed** — so the audit trail is complete — but the `SaleItem` row itself
doesn't individually show the split.

**Why:** `SaleItem` has a single nullable `ProductionBatchId` column (by design, matching
its single-batch assumption from Day 1). Splitting a sale line into multiple `SaleItem`
rows when it crosses a batch boundary was judged unnecessary complexity for a 3-day demo,
especially since the ledger already has full traceability.

**Recommendation:** only worth revisiting if batch-level cost attribution on individual
receipts becomes a real requirement — the ledger already supports it if so.

---

## 4. No frontend-side route guarding by role

**What happened:** the Sidebar hides nav links a role shouldn't use (e.g. Salesperson
never sees "Expenses" in the menu), and the **backend enforces every restriction
server-side** regardless of what the frontend shows. But if a Salesperson manually
navigates to `/operations/finance/expenses`, the page shell loads before the API call
fails with a 403 — there's no route-level redirect stopping them from seeing the empty
page shell first.

**Why:** the spec's actual requirement ("do not rely only on hiding menu links") is about
*authorization*, not about UI polish — and that's satisfied: no unauthorized action can
actually succeed, verified in the handler code itself for the profit-visibility case
specifically. A route guard is a UX nicety on top of that, not a security requirement.

**Recommendation:** low-effort follow-up — wrap role-gated routes in a guard component
that redirects before the page renders, purely for a cleaner experience.

---

## 5. No GST/tax calculation on NoshDesk sales

**What happened:** `SaleItem.GstRate`/`GstAmount` are set to `0` for every NoshDesk sale
line. The boutique sale path's full GST engine (`SaleCalculator`) was not adapted for
NoshDesk pricing.

**Why:** the spec's NoshDesk POS UI list (§6) mentions "line discount," "delivery/extra
charge," and a "total" — it does not list a tax breakdown as part of the Day 3 MVP scope,
and the Feature Catalogue's GST-specific configuration is explicitly listed as something
to "hide/defer unless required for current demo" (§1).

**Recommendation:** if NoshDesk sales need GST in a later phase, the existing
`SaleCalculator` can likely be reused with an updated set of line inputs — it's already
generic over "any line with a price and a GST rate," not boutique-specific by design.

---

## 6. Central Warehouse "sessions" don't exist — by design, not oversight

**What happened:** only physical terminals (not `CentralWarehouse` or `Online`) require
an open Terminal Session before selling. A Central/Online sale can happen any time.

**Why:** there's no physical cash till at a Central Warehouse or an Online channel to
reconcile — the entire Terminal Session concept (Opening Float, Cash In/Out, Counted
Cash) is specifically about a physical till. This matches the spec's own framing: "For
Weekend Bazaar, sale must deduct from the terminal allocation/batch stock... For
online/Central demo sale, stock may deduct directly from Central" — treating Online/Central
as the *lighter-weight* path is the spec's own intent, not an omission.

---

## Carried forward from Day 1 / Day 2 (still true, not re-solved here)

- `InventoryLedger.QuantityBefore/Change/After` remain `int`, not `decimal` — a
  longer-standing gap flagged in Day 1, still present.
- The allocation invariant (`Allocated = Sold + Returned + Wasted + AtTerminal`) is still
  application-layer only, not a DB constraint.
- No automated test suite exists for any day's work — every verification described in
  this and prior reports was manual (either hand-traced code review, or the person
  running the app and reporting back exactly what broke).
