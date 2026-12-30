# Simplified Accounting System

Accounts & Finance module (supplier bills, vouchers, payments, RDLC reporting) — assignment work in progress.

## Technologies (Web Forms stack)

- ASP.NET Web Forms (.NET Framework 4.7.2)
- SQL Server, Dapper, stored procedures
- Ninject, Bootstrap 5

ASP.NET Core REST API will be added separately for workflow endpoints; **user login and user master data use Web Forms + session**, not the Core API.

## Database setup

1. Create/use database **EchoLogyxErp** (see `src/EchoLogyxErp.Accounting.Web/Web.config` connection string `EchoLogyxErpAccounting`).
2. Run scripts in order:
   - `src/Database/Scripts/Company/00_CreateSchema_Accounting.sql`
   - `src/Database/Scripts/Company/01_CreateTable_Company.sql` (optional, for companies)
   - `src/Database/Scripts/Company/02_StoredProcedures_Company.sql`
   - `src/Database/Scripts/Supplier/01_CreateTable_Supplier.sql` (optional)
   - `src/Database/Scripts/Supplier/03_AlterTable_Supplier_PayableAccount.sql`
   - `src/Database/Scripts/Supplier/02_StoredProcedures_Supplier.sql` (re-deploy when supplier procs change; auto-creates payable GL on create)
   - `src/Database/Scripts/UserManagement/01_CreateTable_Role.sql`
   - `src/Database/Scripts/UserManagement/02_CreateTable_AppUser.sql`
   - `src/Database/Scripts/UserManagement/03_StoredProcedures_UserManagement.sql`
   - `src/Database/Scripts/UserManagement/04_Seed_RolesAndUsers.sql`
   - `src/Database/Scripts/MaterialReceive/00_CreateSchema_Inventory.sql`
   - `src/Database/Scripts/MaterialReceive/01_CreateTables_MaterialReceive.sql` (temp table if header/detail already exist)
   - `src/Database/Scripts/MaterialReceive/02_StoredProcedures_MaterialReceive.sql`
   - `src/Database/Scripts/MaterialReceive/03_StoredProcedure_Item.sql`
   - `src/Database/Scripts/SupplierBill/01_CreateTables_SupplierBill.sql`
   - `src/Database/Scripts/SupplierBill/02_StoredProcedures_SupplierBill.sql`
   - `src/Database/Scripts/SupplierBill/03_AlterTable_SupplierBill_VoucherLink.sql`
   - `src/Database/Scripts/SupplierBill/05_StoredProcedure_CreateBvFromSupplierBill.sql` (re-run `02_StoredProcedures_SupplierBill.sql` after)
   - `src/Database/Scripts/Voucher/04_AlterTable_VoucherLine_BillDate.sql`
   - `src/Database/Scripts/MaterialReceive/03_Seed_DemoMaterialReceive.sql` (demo GRN lines for bill preparer)
   - `src/Database/Scripts/ChartOfAccount/01_CreateTables_ChartOfAccount.sql`
   - `src/Database/Scripts/ChartOfAccount/02_StoredProcedures_ChartOfAccount.sql`
   - `src/Database/Scripts/ChartOfAccount/03_StoredProcedure_GetGlAccountsByAccountMain.sql` (report/account autocomplete by AccountMainId)
   - Voucher types / payment modes / cost centers / currencies scripts under `src/Database/Scripts/` as needed for your environment
   - `src/Database/Scripts/Voucher/01_CreateTables_Voucher.sql`
   - `src/Database/Scripts/Voucher/02_StoredProcedures_Voucher.sql`
   - `src/Database/Scripts/Voucher/04_AlterTable_Voucher_Approval.sql` (approval columns; re-run `02_StoredProcedures_Voucher.sql` afterward)
   - `src/Database/Scripts/Voucher/03_Seed_VoucherTypes.sql` (if BV/CP/CR types are not already present)
   - `src/Database/Scripts/Reports/01_StoredProcedure_TrialBalanceReport.sql` (trial balance RDLC data)
   - `src/Database/Scripts/Reports/02_fn_amount_in_words.sql`
   - `src/Database/Scripts/Reports/03_StoredProcedure_GetVoucherReport.sql` (voucher print RDLC data)
   - `src/Database/Scripts/Reports/04_StoredProcedure_GetGeneralLedgerReport.sql` (general ledger RDLC data)
   - `src/Database/Scripts/Reports/05_StoredProcedure_GetSupplierLedgerReport.sql` (supplier ledger RDLC data)
   - `src/Database/Scripts/Reports/06_StoredProcedure_GetPaymentRegisterReport.sql` (payment register RDLC data)
   - Publish `EchoLogyxErp.Accounting.Database` (includes `accounting.GetApAgingReport` for AP aging RDLC data; replaces former `GetApAgingGlMovements`)
   - `src/Database/Scripts/Performance/01_LedgerAndReportIndexes.sql` (ledger/report performance indexes; re-run `01_StoredProcedure_TrialBalanceReport.sql` and voucher `02_StoredProcedures_Voucher.sql` after pulling performance changes)

### Demo users (password for all: `Admin@123`)

| User name   | Role |
|------------|------|
| admin      | System Administrator |
| preparer1  | Bill Preparer |
| exec1      | Accountant Executive |
| clerk1     | Voucher Clerk |
| senior1    | Accountant Senior Executive |
| manager1   | Account Manager |

## Run the Web application

1. Open `src/EchoLogyxErp.slnx` in Visual Studio.
2. Restore NuGet packages for `EchoLogyxErp.Accounting.Web`.
3. Set **EchoLogyxErp.Accounting.Web** as startup project and run (IIS Express).
4. Browse to **Login** — unauthenticated requests redirect to `Login.aspx`.
5. Sign in as `admin` to manage users under **Users**.

## Voucher approval workflow

- **clerk1** (`VOUCHER_CLERK`) — **Accounting vouchers**: saves vouchers as **Submitted** (awaiting approval).
- **senior1** (`ACCT_SENIOR`) — **Voucher approval**: approve or reject with a required rejection reason. Approved vouchers appear in trial balance / general ledger; supplier bill payment (when implemented) uses **Approved** bill vouchers only.

## Supplier bill → BV voucher

- Bills are built from **whole material receives (MRRs)** via `accounting.SaveSupplierBill` and `accounting.SupplierBillDetail`. There is no per-line temp workspace in the app.
- **exec1** accepts a submitted supplier bill on **Bill verification**; the system auto-creates a **BV** voucher (debit store GL per MRR line, credit supplier payable) linked via `SupplierBill.VoucherId`, status **Submitted**.
- **senior1** approves that BV on **Voucher approval**; `SupplierBill.PostedDate` is set when the voucher is approved (posted to GL reports).
- Existing rows with legacy status `Posted` are migrated to **Approved** by `04_AlterTable_Voucher_Approval.sql`.

## User management implementation

- **Auth:** Session-based `PortalUser` in `EchoLogyxErp.Accounting.Shared` (`SessionManager` / `PortalContext`).
- **Security:** `SecurePage` requires login; `AdminPage` requires role `SYS_ADMIN`.
- **Passwords:** PBKDF2 hashing in `EchoLogyxErp.Accounting.Service.Security.PasswordHasher`.
- **Audit:** Company create/update uses the signed-in user id for `CreatedBy` / `UpdatedBy`.

## Material receive (MRR)

- Web page: **Material receive** under Operations (`MaterialReceive.aspx`).
- Inventory GL accounts: dropdown filtered to chart **MapCode 0005** per company.
- Session temp lines (`inventory.MaterialReceiveTempDetail`) follow the same pattern as voucher posting until Save.

## Assumptions

- Demo passwords and single role per user.
- Roles are seeded; admins assign users to roles via **Users** screen.
- Inactive users cannot sign in.