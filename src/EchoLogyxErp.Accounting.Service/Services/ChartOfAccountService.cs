using System;
using System.Collections.Generic;
using System.Linq;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Shared.Models;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IChartOfAccountService
    {
        IReadOnlyList<ChartOfAccountTreeNode> GetChartOfAccount(long companyId);

        void SaveChartOfAccount(ChartOfAccountSaveCommand command);

        void UpdateChartOfAccount(ChartOfAccountSaveCommand command);

        void DeleteGlAccount(long companyId, long accountId);

        IReadOnlyList<AccountListItem> GetGlAccountsByAccountMain(long companyId, long accountMainId, string searchText = null);

        IReadOnlyList<AccountListItem> GetGlAccounts(long companyId);

        bool IsAccountUnderMain(long companyId, long accountId, long accountMainId);
    }

    public class ChartOfAccountService : IChartOfAccountService
    {
        private readonly IChartOfAccountRepository _repository;

        private static readonly string[] ReservedCashBankMapCodes = { "0004", "0128", "0129", "0135" };

        public ChartOfAccountService(IChartOfAccountRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<ChartOfAccountTreeNode> GetChartOfAccount(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            var data = _repository.LoadChartOfAccountData(companyId);
            var lookups = ChartOfAccountLookups.Create(data.Classes, data.Mains, data.Maps, data.Accounts);

            var roots = new List<ChartOfAccountTreeNode>();
            foreach (var category in data.Categories)
            {
                var categoryNode = new ChartOfAccountTreeNode
                {
                    RecordId = category.AccountCategoryId,
                    ControlCode = "T",
                    ParentCode = "0",
                    Code = category.CategoryCode,
                    Text = category.CategoryName,
                    Name = category.CategoryName,
                    Expanded = true
                };

                categoryNode.Items = lookups.ClassesByCategory[category.AccountCategoryId]
                    .Select(ac => BuildClassNode(ac, lookups))
                    .ToList();

                roots.Add(categoryNode);
            }

            return roots;
        }

        public void SaveChartOfAccount(ChartOfAccountSaveCommand command)
        {
            ValidateCommand(command);
            var name = GetAccountName(command);
            var controlCode = command.ControlCode?.Trim().ToUpperInvariant();
            var childControlCode = string.IsNullOrWhiteSpace(command.ChildControlCode)
                ? string.Empty
                : command.ChildControlCode.Trim().ToUpperInvariant();

            switch (controlCode)
            {
                case "T":
                case "G":
                    throw new ArgumentException("Cannot add an account under the selected node.");

                case "A":
                    var accountClass = ResolveAccountClass(command);
                    if (_repository.AccountMainNameExists(command.CompanyId, name, null))
                    {
                        throw new ArgumentException("Group name '" + name + "' already exists.");
                    }

                    if (_repository.CreateAccountMain(command.CompanyId, accountClass.AccountClassId, name) <= 0)
                    {
                        throw new ArgumentException("Main group could not be created. Check class selection or code sequence.");
                    }

                    break;

                case "M":
                    var main = ResolveAccountMain(command);
                    if (_repository.AccountMapNameExists(command.CompanyId, name, null))
                    {
                        throw new ArgumentException("Group name '" + name + "' already exists.");
                    }

                    if (_repository.CreateAccountMap(command.CompanyId, main.AccountMainId, null, name) <= 0)
                    {
                        throw new ArgumentException("Map class could not be created.");
                    }

                    break;

                case "N":
                    SaveUnderMap(command, name, childControlCode);
                    break;

                default:
                    throw new ArgumentException("Select an account class, main class, or map class before adding.");
            }
        }

        public void UpdateChartOfAccount(ChartOfAccountSaveCommand command)
        {
            ValidateCommand(command);
            if (command.RecordId <= 0)
            {
                throw new ArgumentException("Select an account before updating.");
            }

            var name = GetAccountName(command);
            var controlCode = command.ControlCode?.Trim().ToUpperInvariant();

            switch (controlCode)
            {
                case "T":
                case "A":
                    throw new ArgumentException("Cannot update the selected account.");

                case "M":
                    if (_repository.AccountMainNameExists(command.CompanyId, name, command.RecordId))
                    {
                        throw new ArgumentException("Group name '" + name + "' already exists.");
                    }

                    if (!_repository.UpdateAccountMain(command.RecordId, command.CompanyId, name))
                    {
                        throw new ArgumentException("Main group could not be updated.");
                    }

                    break;

                case "N":
                    if (_repository.AccountMapNameExists(command.CompanyId, name, command.RecordId))
                    {
                        throw new ArgumentException("Group name '" + name + "' already exists.");
                    }

                    if (!_repository.UpdateAccountMap(command.RecordId, command.CompanyId, name))
                    {
                        throw new ArgumentException("Map class could not be updated.");
                    }

                    break;

                case "G":
                    if (_repository.AccountNameExists(command.CompanyId, name, command.RecordId))
                    {
                        throw new ArgumentException("Account head '" + name + "' already exists.");
                    }

                    if (!_repository.UpdateAccount(command.RecordId, command.CompanyId, name))
                    {
                        throw new ArgumentException("Account head could not be updated.");
                    }

                    break;

                default:
                    throw new ArgumentException("Select a main class, map class, or account head before updating.");
            }
        }

        public void DeleteGlAccount(long companyId, long accountId)
        {
            if (companyId <= 0 || accountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accountId));
            }

            if (_repository.AccountHasVoucherLines(accountId))
            {
                throw new ArgumentException("Transactions exist for this account. It cannot be deleted.");
            }

            if (!_repository.DeleteAccount(accountId, companyId))
            {
                throw new ArgumentException("GL account could not be deleted.");
            }
        }

        private sealed class ChartOfAccountLookups
        {
            public ILookup<long, AccountClassListItem> ClassesByCategory { get; private set; }

            public ILookup<long, AccountMainListItem> MainsByClass { get; private set; }

            public ILookup<MapParentKey, AccountMapListItem> MapsByParent { get; private set; }

            public ILookup<long, AccountListItem> AccountsByMap { get; private set; }

            public static ChartOfAccountLookups Create(
                List<AccountClassListItem> classes,
                List<AccountMainListItem> mains,
                List<AccountMapListItem> maps,
                List<AccountListItem> accounts)
            {
                return new ChartOfAccountLookups
                {
                    ClassesByCategory = classes.ToLookup(c => c.AccountCategoryId),
                    MainsByClass = mains.ToLookup(m => m.AccountClassId),
                    MapsByParent = maps.ToLookup(m => new MapParentKey(m.AccountMainId, NormalizeParentMapCode(m.ParentMapCode))),
                    AccountsByMap = accounts.ToLookup(a => a.AccountMapId)
                };
            }
        }

        private readonly struct MapParentKey : IEquatable<MapParentKey>
        {
            public MapParentKey(long accountMainId, string parentMapCode)
            {
                AccountMainId = accountMainId;
                ParentMapCode = parentMapCode ?? string.Empty;
            }

            public long AccountMainId { get; }

            public string ParentMapCode { get; }

            public bool Equals(MapParentKey other)
            {
                return AccountMainId == other.AccountMainId
                    && string.Equals(ParentMapCode, other.ParentMapCode, StringComparison.OrdinalIgnoreCase);
            }

            public override bool Equals(object obj)
            {
                return obj is MapParentKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (AccountMainId.GetHashCode() * 397)
                        ^ StringComparer.OrdinalIgnoreCase.GetHashCode(ParentMapCode ?? string.Empty);
                }
            }
        }

        private static string NormalizeParentMapCode(string parentMapCode)
        {
            return string.IsNullOrEmpty(parentMapCode) ? "0000" : parentMapCode;
        }

        private static ChartOfAccountTreeNode BuildClassNode(AccountClassListItem ac, ChartOfAccountLookups lookups)
        {
            return new ChartOfAccountTreeNode
            {
                RecordId = ac.AccountClassId,
                ControlCode = "A",
                ParentCode = ac.CategoryCode,
                Code = ac.ClassCode,
                Text = ac.ClassName,
                Name = ac.ClassName,
                Expanded = false,
                Items = lookups.MainsByClass[ac.AccountClassId]
                    .Select(mc => BuildMainNode(mc, lookups))
                    .ToList()
            };
        }

        private static ChartOfAccountTreeNode BuildMainNode(AccountMainListItem mc, ChartOfAccountLookups lookups)
        {
            var prefix = mc.ClassCode + mc.MainCode;
            return new ChartOfAccountTreeNode
            {
                RecordId = mc.AccountMainId,
                ControlCode = "M",
                ParentCode = mc.ClassCode,
                Code = prefix,
                Text = mc.MainName,
                Name = mc.MainName,
                Expanded = false,
                Items = BuildMapChildren(lookups, mc.AccountMainId, mc.ClassCode, mc.MainCode, "0000", new HashSet<string>())
            };
        }

        private static List<ChartOfAccountTreeNode> BuildMapChildren(
            ChartOfAccountLookups lookups,
            long accountMainId,
            string classCode,
            string mainCode,
            string parentMapCode,
            HashSet<string> visited)
        {
            var prefix = classCode + mainCode;
            var parentKey = new MapParentKey(accountMainId, parentMapCode);
            var nodes = new List<ChartOfAccountTreeNode>();
            foreach (var map in lookups.MapsByParent[parentKey])
            {
                List<ChartOfAccountTreeNode> childMaps = new List<ChartOfAccountTreeNode>();
                if (!string.IsNullOrEmpty(map.MapCode) && visited.Add(map.MapCode))
                {
                    childMaps = BuildMapChildren(lookups, accountMainId, classCode, mainCode, map.MapCode, visited);
                    visited.Remove(map.MapCode);
                }

                var glHeads = childMaps.Count == 0
                    ? lookups.AccountsByMap[map.AccountMapId]
                        .Select(sc => new ChartOfAccountTreeNode
                        {
                            RecordId = sc.AccountId,
                            ControlCode = "G",
                            ParentCode = prefix + map.MapCode,
                            Code = sc.AccountCode,
                            MapCode = sc.MapCode,
                            Text = sc.AccountCode + "--" + sc.AccountName,
                            Name = sc.AccountName,
                            Expanded = false
                        })
                        .ToList()
                    : new List<ChartOfAccountTreeNode>();

                nodes.Add(new ChartOfAccountTreeNode
                {
                    RecordId = map.AccountMapId,
                    ControlCode = "N",
                    ParentCode = parentMapCode == "0000" ? prefix : prefix + parentMapCode,
                    Code = prefix + map.MapCode,
                    MapCode = map.MapCode,
                    Text = map.MapName,
                    Name = map.MapName,
                    Expanded = false,
                    HasChildMaps = childMaps.Count > 0,
                    HasGlHeads = glHeads.Count > 0,
                    Items = childMaps.Count > 0 ? childMaps : glHeads
                });
            }

            return nodes;
        }

        private void SaveUnderMap(ChartOfAccountSaveCommand command, string accountName, string childControlCode)
        {
            if (string.IsNullOrEmpty(childControlCode))
            {
                childControlCode = "G";
            }

            var selectedMap = ResolveSelectedMap(command);

            if (childControlCode == "N")
            {
                SaveChildMap(command.CompanyId, selectedMap, accountName);
                return;
            }

            if (childControlCode != "G")
            {
                throw new ArgumentException("Select Add Child Map or Add GL.");
            }

            SaveGlUnderMap(command.CompanyId, selectedMap, accountName);
        }

        private AccountMap ResolveSelectedMap(ChartOfAccountSaveCommand command)
        {
            if (string.IsNullOrEmpty(command.Code) || command.Code.Length < 8)
            {
                throw new ArgumentException("Select a map class before adding.");
            }

            AccountMap selectedMap = null;
            if (command.RecordId > 0)
            {
                selectedMap = _repository.GetAccountMapById(command.RecordId);
            }

            if (selectedMap == null)
            {
                var mapCode = !string.IsNullOrWhiteSpace(command.MapCode)
                    ? command.MapCode
                    : command.Code.Substring(command.Code.Length - 4, 4);
                selectedMap = _repository.GetAccountMapByMapCode(command.CompanyId, mapCode);
            }

            if (selectedMap == null)
            {
                throw new ArgumentException("Map class was not found.");
            }

            var listItem = _repository.GetMaps(command.CompanyId).FirstOrDefault(m => m.AccountMapId == selectedMap.AccountMapId);
            if (listItem == null)
            {
                throw new ArgumentException("Map class was not found.");
            }

            var expectedCode = listItem.ClassCode + listItem.MainCode + listItem.MapCode;
            if (!string.Equals(expectedCode, command.Code, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Select a map class before adding.");
            }

            return selectedMap;
        }

        private void SaveChildMap(long companyId, AccountMap parentMap, string accountName)
        {
            if (IsReservedCashBankMap(parentMap.MapCode))
            {
                throw new ArgumentException("Cash and bank maps cannot have child maps.");
            }

            var glUnderParent = _repository.GetAccounts(companyId).Any(a => a.AccountMapId == parentMap.AccountMapId);
            if (glUnderParent)
            {
                throw new ArgumentException("Cannot add a child map under a map that already has account heads.");
            }

            if (_repository.AccountMapNameExists(companyId, accountName, null))
            {
                throw new ArgumentException("Group name '" + accountName + "' already exists.");
            }

            if (_repository.CreateAccountMap(companyId, parentMap.AccountMainId, parentMap.AccountMapId, accountName) <= 0)
            {
                throw new ArgumentException("Child map class could not be created.");
            }
        }

        private void SaveGlUnderMap(long companyId, AccountMap selectedMap, string accountName)
        {
            if (selectedMap == null || selectedMap.AccountMapId <= 0)
            {
                throw new ArgumentException("Select a leaf map class in the tree, then click Add GL.");
            }

            if (selectedMap.CompanyId != companyId)
            {
                throw new ArgumentException("The selected map does not belong to the current company. Reselect the company and map.");
            }

            var hasChildMaps = _repository.GetMaps(companyId)
                .Any(m => m.ParentAccountMapId == selectedMap.AccountMapId);
            if (hasChildMaps)
            {
                throw new ArgumentException("Cannot add an account head under a map that already has child maps.");
            }

            if (_repository.AccountNameExists(companyId, accountName, null))
            {
                throw new ArgumentException("Account head '" + accountName + "' already exists.");
            }

            var createResult = _repository.CreateAccount(companyId, selectedMap.AccountMapId, accountName);
            if (createResult.AccountId <= 0)
            {
                var message = string.IsNullOrWhiteSpace(createResult.ErrorMessage)
                    ? "Account head could not be created. Re-run ChartOfAccount stored procedures on the database if this persists."
                    : createResult.ErrorMessage;
                throw new ArgumentException(message);
            }
        }

        private AccountClassListItem ResolveAccountClass(ChartOfAccountSaveCommand command)
        {
            var classCode = command.Code?.Trim();
            var match = _repository.GetClasses(command.CompanyId)
                .FirstOrDefault(c => string.Equals(c.ClassCode, classCode, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                throw new ArgumentException("Select an account class before adding.");
            }

            return match;
        }

        private AccountMain ResolveAccountMain(ChartOfAccountSaveCommand command)
        {
            if (command.RecordId > 0)
            {
                var existing = _repository.GetAccountMainById(command.RecordId);
                if (existing != null && existing.CompanyId == command.CompanyId)
                {
                    return existing;
                }
            }

            throw new ArgumentException("Select a main class before adding a map.");
        }

        private static void ValidateCommand(ChartOfAccountSaveCommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (command.CompanyId <= 0)
            {
                throw new ArgumentException("Select a company.");
            }

            if (string.IsNullOrWhiteSpace(command.ControlCode) || string.IsNullOrWhiteSpace(command.Code))
            {
                throw new ArgumentException("Select an account before saving.");
            }

            if (string.IsNullOrWhiteSpace(GetAccountName(command)))
            {
                throw new ArgumentException("Name is required.");
            }
        }

        private static string GetAccountName(ChartOfAccountSaveCommand command)
        {
            if (!string.IsNullOrWhiteSpace(command.Name))
            {
                return command.Name.Trim();
            }

            return string.Empty;
        }

        private static bool IsReservedCashBankMap(string mapCode)
        {
            return ReservedCashBankMapCodes.Any(code =>
                string.Equals(code, mapCode, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<AccountListItem> GetGlAccountsByAccountMain(long companyId, long accountMainId, string searchText = null)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            if (accountMainId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accountMainId));
            }

            var accounts = _repository
                .GetGlAccountsByAccountMain(companyId, accountMainId, searchText)
                .OrderBy(a => a.AccountCode)
                .ToList();

            return accounts;
        }

        public IReadOnlyList<AccountListItem> GetGlAccounts(long companyId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId));
            }

            return _repository
                .GetAccounts(companyId)
                .OrderBy(a => a.AccountCode)
                .ToList();
        }

        public bool IsAccountUnderMain(long companyId, long accountId, long accountMainId)
        {
            if (companyId <= 0 || accountId <= 0 || accountMainId <= 0)
            {
                return false;
            }

            var account = _repository.GetAccountById(accountId);
            return account != null
                && account.CompanyId == companyId
                && account.AccountMainId == accountMainId;
        }
    }
}