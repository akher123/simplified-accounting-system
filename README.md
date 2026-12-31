# Simplified Accounting System

Accounts & Finance module for supplier bills, vouchers, supplier payments, and RDLC financial reporting.

## Features and functional requirements

- **Supplier Bill Creation & Submission** — Bill preparer creates supplier bills from posted material receives (MRR), saves drafts, and submits for verification (`SupplierBills.aspx`; `accounting.SaveSupplierBill`, `SubmitSupplierBill`).
- **Supplier Bill Verification** — Accountant Executive reviews submitted bills (accept, reject, return for correction). On accept, the system auto-creates a linked **BV** (bill voucher) in **Submitted** status (`SupplierBillVerification.aspx`; `CreateBvVoucherFromSupplierBill`).
- **Voucher Verification** — Senior accountant approves or rejects accounting vouchers (including BV from verified bills) with a required rejection reason. Approved vouchers post to the general ledger and trial balance (`VoucherApproval.aspx`).
- **Accounting Voucher Management**
  - **Chart of Accounts** — Company-scoped GL hierarchy maintenance (`ChartOfAccounts.aspx`).
  - **Supplier account creation** — Supplier master with automatic payable GL account on create (`Suppliers.aspx`; `Supplier/02_StoredProcedures_Supplier.sql`).
  - **Store integration in MRR** — Material receive records inventory/store lines against chart accounts (MapCode `0005`) before bills reference those receives (`MaterialReceive.aspx`).
  - **Manual voucher entry** — Voucher clerk creates payment, receipt, and journal vouchers (`VoucherPosting.aspx`).
- **Supplier Payment Processing** — Cash/payment vouchers (CP/BP/LCP) with bill allocation against **approved** bill vouchers; payments appear in the payment register (`VoucherPosting.aspx`).
- **Financial Reporting – RDLC** — Microsoft Report Viewer reports backed by SQL stored procedures: Trial Balance, General Ledger, Supplier Ledger, AP Aging, Payment Register, and printable voucher (`Reports/*.rdlc`).

**Typical roles:** `preparer1` (bills) → `exec1` (bill verification) → `clerk1` (voucher entry) → `senior1` (voucher approval).

## Technologies and frameworks

| Area | Stack |
|------|--------|
| UI | ASP.NET Web Forms (.NET Framework 4.7.2), Bootstrap 5 |
| Reporting | Microsoft Report Viewer 15, RDLC |
| Application layers | `EchoLogyxErp.Accounting.Web` → `Service` → `Data` → `Shared` |
| Database | SQL Server, Dapper, stored procedures (`accounting`, `inventory` schemas) |
| DI | Ninject |
| Security | Session-based login, role-specific page bases (`SecurePage`), PBKDF2 password hashing |
| Database project (optional) | `EchoLogyxErp.Accounting.Database` (SSDT publish for procs such as AP aging) |

Authentication and user master data use Web Forms and session, not a separate REST API.

## Database setup

1. Create or use database **EchoLogyxErp** and align the connection string `EchoLogyxErpAccounting` in `src/EchoLogyxErp.Accounting.Web/Web.config`.
2. Execute scripts under `src/Database/Scripts/` in this order (re-run dependent procedure scripts when a script header says so):

   | Step | Scripts |
   |------|---------|
   | 1 | `Company/00_CreateSchema_Accounting.sql`, `01_CreateTable_Company.sql`, `02_StoredProcedures_Company.sql` |
   | 2 | `UserManagement/01` → `04` (tables, procedures, seed roles and users) |
   | 3 | `MaterialReceive/00` → `03` (inventory schema, MRR tables and procs; optional `03_Seed_DemoMaterialReceive.sql`) |
   | 4 | `Supplier/01_CreateTable_Supplier.sql`, `03_AlterTable_Supplier_PayableAccount.sql`, `02_StoredProcedures_Supplier.sql` |
   | 5 | `ChartOfAccount/01`, `02`, `03` |
   | 6 | `SupplierBill/01`, `03`, `02`, `05` (re-run `02` after `05` if instructed in scripts) |
   | 7 | Root: `accounting.VoucherType.*`, `accounting.PaymentMode.*`, `accounting.CostCenter*.sql`, `accounting.Currency.Procedures.sql` as needed |
   | 8 | `Voucher/01`, `04`, `02`, `04_AlterTable_VoucherLine_BillDate.sql`, `03_Seed_VoucherTypes.sql` |
   | 9 | `Reports/01` → `06`, `02_fn_amount_in_words.sql` |
   | 10 | Optional: `Performance/01_LedgerAndReportIndexes.sql` (then refresh trial balance and voucher procs per script notes) |

3. Optional: publish `src/EchoLogyxErp.Accounting.Database` to deploy report procedures (e.g. `GetApAgingReport`).

### Demo users (password for all: `Admin@123`)

| User | Role |
|------|------|
| admin | System Administrator |
| preparer1 | Bill Preparer |
| exec1 | Accountant Executive |
| clerk1 | Voucher Clerk |
| senior1 | Accountant Senior Executive |
| manager1 | Account Manager |

## Application setup and run

1. Open `src/EchoLogyxErp.slnx` in Visual Studio.
2. Restore NuGet packages for `EchoLogyxErp.Accounting.Web`.
3. Set **EchoLogyxErp.Accounting.Web** as the startup project and run (IIS Express).
4. Sign in at **Login** — unauthenticated requests redirect to `Login.aspx`.
5. Use **Master setup**, **Operations**, and **Reports** navigation to exercise each functional requirement.

## Implementation approach

- **Layered Web Forms:** Pages use Ninject-injected services; repositories call stored procedures via Dapper with explicit parameters and output values.
- **Company scope:** The signed-in user's company id filters master data and transactions.
- **Workflow statuses:** Supplier bills and vouchers move through draft/submitted/approved (or rejected) states; separation of duties is enforced by role-specific pages.
- **MRR → bill → GL:** Bills are built from whole material receives (no per-line bill workspace). Bill verification creates a BV voucher (debit store/inventory GL per MRR line, credit supplier payable) linked on `SupplierBill.VoucherId`. Senior approval of BV sets bill `PostedDate` and exposes amounts on ledger reports.
- **Payments:** Payment vouchers reference approved bill vouchers; reporting procs aggregate CP/BP/LCP for the payment register and AP aging.
- **RDLC:** Report pages load `.rdlc` definitions; datasets are populated from dedicated `accounting.Get*Report` stored procedures through `ReportService` / `ReportRepository`.