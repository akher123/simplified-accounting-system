# Simplified Accounting System

Simplified **Accounts & Finance** module covering supplier bill management, accounting vouchers, payment processing, and financial reporting.

## Features and functional requirements

### 1. Objective

Develop a simplified Accounts & Finance module focusing on **Supplier Bill Management**, **Accounting Voucher Management**, **Payment Processing**, and **Financial Reporting**.

The assignment evaluates understanding of accounting fundamentals, business workflows, database design, application development, and financial reporting.

### 2. Functional requirements

#### A. Supplier Bill Creation & Submission

Create a supplier bill management interface that loads predefined demo purchase and consumption data. In production, this data would be sourced by an API; in this solution it comes from seeded material receives (MRR) and related inventory transactions.

Users select relevant transactions and prepare supplier bills for the Accountant Executive, including supplier information, bill reference, date, quantity, rate, amount, and other financial details.

**Implementation:** `SupplierBills.aspx` (Bill Preparer); billable receives from `GetBillableMaterialReceives`; save/submit via `SaveSupplierBill` / `SubmitSupplierBill`. Master data: `Suppliers.aspx`, demo MRR via seed / `MaterialReceive.aspx`.

#### B. Supplier Bill Verification

The Accountant Executive verifies bill information against available purchase/consumption records and may **Accept**, **Reject**, or **Return for Correction**.

**Implementation:** `SupplierBillVerification.aspx` (`exec1`); journal preview before accept; on accept, linked **BV** (bill voucher) is created in **Submitted** status (`CreateBvVoucherFromSupplierBill`).

#### C. Accounting Voucher Management

After bill acceptance, generate an accounting voucher using **double-entry bookkeeping** (debit and credit), with selection of relevant **General Ledger (GL)** accounts. Submit the voucher to the Accountant Senior Executive for verification.

Supporting capabilities include chart of accounts, supplier payable GL creation, store/inventory GL on material receive, and manual voucher entry (payment, receipt, journal).

**Implementation:** Auto **BV** on bill accept; GL lines from MRR store accounts and supplier payable; additional vouchers on `VoucherPosting.aspx`; master GL on `ChartOfAccounts.aspx`. Clerk submits vouchers as **Submitted** (`clerk1`).

#### D. Voucher Verification

The Accountant Senior Executive reviews submitted vouchers with **approval** and **rejection** (rejection requires a reason). Only **approved** vouchers proceed to payment processing and post to ledger reports.

**Implementation:** `VoucherApproval.aspx` (`senior1`); `SetVoucherApproval`; approved BV sets supplier bill `PostedDate`.

#### E. Supplier Payment Processing

Provide an interface for the **Account Manager** to view **approved and outstanding** supplier bills, supporting **full and partial** payments and generating a **Payment Voucher**.

**Implementation:** `VoucherPosting.aspx` — select approved bill vouchers (`GetPendingBillVouchers`), enter payment amount and modes (CP/BP/LCP), submit payment voucher. Intended role: `manager1` (Account Manager); voucher clerk may also post vouchers per seeded roles.

### 3. Financial Reporting – RDLC

RDLC reports (Microsoft Report Viewer) with filters where applicable (date range, supplier, account, voucher reference):

| Report | Page | Typical filters |
|--------|------|-----------------|
| Supplier Ledger Statement | `SupplierLedgerReport.aspx` | Date range, supplier (payable account) |
| Accounts Payable Aging Report | `ApAgingReport.aspx` | As-of date, supplier |
| General Ledger Report | `GeneralLedgerReport.aspx` | Date range, GL account |
| Trial Balance | `TrialBalanceReport.aspx` | Date range |
| Supplier Payment Register | `PaymentRegisterReport.aspx` | Date range |

Report datasets are loaded from `accounting.Get*Report` stored procedures via `ReportService` / `ReportRepository` (`Reports/*.rdlc`).

### Role map (demo seed)

| User | Role | Primary workflow |
|------|------|------------------|
| preparer1 | Bill Preparer | A — bill creation & submission |
| exec1 | Accountant Executive | B — bill verification |
| clerk1 | Voucher Clerk | C — manual voucher entry |
| senior1 | Accountant Senior Executive | D — voucher verification |
| manager1 | Account Manager | E — supplier payment processing |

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

### Demo users (when included in seed)

The seed gives these users a starting password, which is not published here. Give every user a different password before real use.

Role rules for the API and the React app are listed under **Access by role** in `simplified-accounting-dotnetcore/README.md`. The API role checks do not protect the Web Forms pages, so restrict or retire that app separately.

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