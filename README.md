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
| Database project (SSDT) | `EchoLogyxErp.Accounting.Database` — primary deploy for schema, tables, and stored procedures |

Authentication and user master data use Web Forms and session, not a separate REST API.

## Database setup

**Prerequisites:** SQL Server (or LocalDB), Visual Studio with **SQL Server Data Tools (SSDT)** for the database project (SQL170 provider).

### 1. Publish the database project (schema and procedures)

1. Open `src/EchoLogyxErp.slnx` in Visual Studio.
2. Right-click **EchoLogyxErp.Accounting.Database** → **Publish**.
3. Configure the **target connection** (for example `localhost` or `(localdb)\MSSQLLocalDB`) and set **Database name** to `EchoLogyxErp`.
4. Click **Publish** (or **Generate Script** first, then run the script). This creates or updates `EchoLogyxErp` with `accounting` and `inventory` tables, functions, and stored procedures from `src/EchoLogyxErp.Accounting.Database/`.

After building the project, you can also publish the dacpac with SqlPackage, for example:

`SqlPackage /Action:Publish /SourceFile:"src\EchoLogyxErp.Accounting.Database\bin\Debug\EchoLogyxErp.Accounting.Database.dacpac" /TargetConnectionString:"Data Source=localhost;Initial Catalog=EchoLogyxErp;Integrated Security=True;TrustServerCertificate=True"`

### 2. Run the seed script (reference data)

Execute against `EchoLogyxErp` **after** a successful publish:

- **Script:** `src/EchoLogyxErp.Accounting.Database/Scripts/Seed/EchoLogyxErp_Seed.sql`
- **SSMS:** Open the file, select database `EchoLogyxErp`, execute.
- **sqlcmd:**  
  `sqlcmd -S localhost -d EchoLogyxErp -E -i "src\EchoLogyxErp.Accounting.Database\Scripts\Seed\EchoLogyxErp_Seed.sql"`

The seed file is not part of the dacpac build; it loads demo/reference data (roles, users, companies, chart setup, voucher types, optional MRR demo, and similar). Replace the placeholder seed file with your full script when ready.

### 3. Web application connection string

Set connection string `EchoLogyxErpAccounting` in `src/EchoLogyxErp.Accounting.Web/Web.config` to the same server and database used in step 1.

### Legacy incremental scripts

`src/Database/Scripts/` remains for historical or one-off development alters. **Assignment and fresh environments:** use SSDT publish + `EchoLogyxErp_Seed.sql` only.

### Demo users (password for all: `Admin@123`, when included in seed)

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
- **Database deployment:** The SSDT project is the source of truth for schema and procedures; `EchoLogyxErp_Seed.sql` loads demo/reference data after publish.