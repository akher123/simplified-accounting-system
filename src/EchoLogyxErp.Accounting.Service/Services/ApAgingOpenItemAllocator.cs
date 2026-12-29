using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Service.Services
{
    internal static class ApAgingOpenItemAllocator
    {
        private const string TotalRowCode = "TOTAL";

        public static IReadOnlyList<ApAgingReportRow> BuildReportRows(IEnumerable<ApAgingMovementRow> movements)
        {
            var list = movements?.ToList() ?? new List<ApAgingMovementRow>();
            if (list.Count == 0)
            {
                return Array.Empty<ApAgingReportRow>();
            }

            var first = list[0];
            var asOf = first.AS_OF_DATE.Date;
            var headerName = first.COMP_NAME;
            var headerAddr = first.COMP_ADDRESS;
            var userId = first.USER_ID;
            var asOfLabel = string.Format(CultureInfo.InvariantCulture, "As of {0:dd MMM yyyy}", asOf);

            var rows = new List<ApAgingReportRow>();

            foreach (var supplierGroup in list.GroupBy(m => m.SUPPLIER_ID).OrderBy(g => g.First().SUPPLIER_CODE))
            {
                var reportRow = AllocateSupplier(supplierGroup.ToList(), asOf);
                if (reportRow == null)
                {
                    continue;
                }

                reportRow.COMP_NAME = headerName;
                reportRow.COMP_ADDRESS = headerAddr;
                reportRow.AS_OF_DATE = asOf;
                reportRow.AS_OF_LABEL = asOfLabel;
                reportRow.USER_ID = userId;
                rows.Add(reportRow);
            }

            if (rows.Count == 0)
            {
                return Array.Empty<ApAgingReportRow>();
            }

            rows.Add(new ApAgingReportRow
            {
                COMP_NAME = headerName,
                COMP_ADDRESS = headerAddr,
                AS_OF_DATE = asOf,
                AS_OF_LABEL = asOfLabel,
                USER_ID = userId,
                SUPPLIER_CODE = TotalRowCode,
                SUPPLIER_NAME = string.Empty,
                AMT_0_30 = rows.Sum(r => r.AMT_0_30),
                AMT_31_60 = rows.Sum(r => r.AMT_31_60),
                AMT_61_90 = rows.Sum(r => r.AMT_61_90),
                AMT_OVER_90 = rows.Sum(r => r.AMT_OVER_90),
                TOTAL_PAYABLE = rows.Sum(r => r.TOTAL_PAYABLE)
            });

            return rows;
        }

        private static ApAgingReportRow AllocateSupplier(IReadOnlyList<ApAgingMovementRow> lines, DateTime asOf)
        {
            var supplierCode = lines[0].SUPPLIER_CODE ?? string.Empty;
            var supplierName = lines[0].SUPPLIER_NAME ?? string.Empty;

            var totalDebit = lines.Sum(l => l.DEBIT_AMOUNT);
            var totalCredit = lines.Sum(l => l.CREDIT_AMOUNT);
            var netPayable = totalDebit - totalCredit;
            if (netPayable <= 0)
            {
                return null;
            }

            var openDebits = lines
                .Where(l => l.DEBIT_AMOUNT > 0)
                .Select(l => new OpenDebit
                {
                    AgingDate = l.AGING_DATE.Date,
                    PostDate = l.POST_DATE.Date,
                    VoucherLineId = l.VOUCHER_LINE_ID,
                    Remaining = l.DEBIT_AMOUNT
                })
                .OrderBy(d => d.AgingDate)
                .ThenBy(d => d.PostDate)
                .ThenBy(d => d.VoucherLineId)
                .ToList();

            var paymentPool = lines.Sum(l => l.CREDIT_AMOUNT);
            foreach (var debit in openDebits)
            {
                if (paymentPool <= 0)
                {
                    break;
                }

                var applied = Math.Min(debit.Remaining, paymentPool);
                debit.Remaining -= applied;
                paymentPool -= applied;
            }

            decimal bucket0_30;
            decimal bucket31_60;
            decimal bucket61_90;
            decimal bucketOver90;
            SumBuckets(openDebits, asOf, out bucket0_30, out bucket31_60, out bucket61_90, out bucketOver90);

            var bucketSum = bucket0_30 + bucket31_60 + bucket61_90 + bucketOver90;
            if (netPayable > bucketSum + 0.005m)
            {
                // Residual net (e.g. opening balance not tied to dated debit lines) ages in 90+.
                bucketOver90 += netPayable - bucketSum;
            }

            var total = bucket0_30 + bucket31_60 + bucket61_90 + bucketOver90;
            if (total <= 0)
            {
                return null;
            }

            return new ApAgingReportRow
            {
                SUPPLIER_CODE = supplierCode,
                SUPPLIER_NAME = supplierName,
                AMT_0_30 = bucket0_30,
                AMT_31_60 = bucket31_60,
                AMT_61_90 = bucket61_90,
                AMT_OVER_90 = bucketOver90,
                TOTAL_PAYABLE = total
            };
        }

        private static void SumBuckets(
            IEnumerable<OpenDebit> openDebits,
            DateTime asOf,
            out decimal bucket0_30,
            out decimal bucket31_60,
            out decimal bucket61_90,
            out decimal bucketOver90)
        {
            bucket0_30 = 0;
            bucket31_60 = 0;
            bucket61_90 = 0;
            bucketOver90 = 0;

            foreach (var debit in openDebits)
            {
                if (debit.Remaining <= 0)
                {
                    continue;
                }

                var days = (asOf - debit.AgingDate).Days;
                if (days < 0)
                {
                    days = 0;
                }

                if (days <= 30)
                {
                    bucket0_30 += debit.Remaining;
                }
                else if (days <= 60)
                {
                    bucket31_60 += debit.Remaining;
                }
                else if (days <= 90)
                {
                    bucket61_90 += debit.Remaining;
                }
                else
                {
                    bucketOver90 += debit.Remaining;
                }
            }
        }

        private sealed class OpenDebit
        {
            public DateTime AgingDate { get; set; }

            public DateTime PostDate { get; set; }

            public long VoucherLineId { get; set; }

            public decimal Remaining { get; set; }
        }
    }
}