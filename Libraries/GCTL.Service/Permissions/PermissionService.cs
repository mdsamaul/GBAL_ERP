using GCTL.Core.Data;
using GCTL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GCTL.Service.Permissions
{
    public class PermissionService : IPermissionService
    {
        private readonly IRepository<CoreAccessCode> accessCodeRepository;
        private readonly IMemoryCache? _cache;

        private sealed record PermissionEntry(
            string? ControllerName,
            string? ViewName,
            bool TitleCheck,
            bool CheckAdd,
            bool CheckEdit,
            bool CheckDelete,
            bool CheckPrint);

        public PermissionService(IRepository<CoreAccessCode> accessCodeRepository, IMemoryCache? cache = null)
        {
            this.accessCodeRepository = accessCodeRepository;
            _cache = cache;
        }

        private async Task<List<PermissionEntry>> GetEntriesAsync(string accessCode)
        {
            var cCode = accessCode.Trim();
            var cacheKey = $"Permissions_{cCode}";

            if (_cache != null && _cache.TryGetValue(cacheKey, out List<PermissionEntry>? cached) && cached != null)
            {
                return cached;
            }

            var entries = await accessCodeRepository.All()
                .AsNoTracking()
                .Where(x => x.AccessCodeId == cCode)
                .Select(x => new PermissionEntry(
                    x.ControllerName,
                    x.ViewName,
                    x.TitleCheck,
                    x.CheckAdd,
                    x.CheckEdit,
                    x.CheckDelete,
                    x.CheckPrint))
                .ToListAsync();

            _cache?.Set(cacheKey, entries, TimeSpan.FromMinutes(5));
            return entries;
        }

        private static bool MatchController(PermissionEntry e, string controllerName) =>
            !string.IsNullOrEmpty(e.ControllerName) &&
            string.Equals(e.ControllerName.Trim(), controllerName, StringComparison.OrdinalIgnoreCase);

        private static bool MatchControllerAction(PermissionEntry e, string controllerName, string? actionName) =>
            MatchController(e, controllerName) &&
            string.Equals(e.ViewName?.Trim(), actionName, StringComparison.OrdinalIgnoreCase);

        // ---------- Controller-only ----------
        public async Task<bool> HasPagePermissionByControllerAsync(string accessCode, string controllerName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchController(x, controllerName.Trim()) && x.TitleCheck);
        }

        public async Task<bool> HasAddPermissionByControllerAsync(string accessCode, string controllerName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchController(x, controllerName.Trim()) && x.CheckAdd);
        }

        public async Task<bool> HasEditPermissionByControllerAsync(string accessCode, string controllerName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchController(x, controllerName.Trim()) && x.CheckEdit);
        }

        public async Task<bool> HasDeletePermissionByControllerAsync(string accessCode, string controllerName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchController(x, controllerName.Trim()) && x.CheckDelete);
        }

        public async Task<bool> HasPrintPermissionByControllerAsync(string accessCode, string controllerName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchController(x, controllerName.Trim()) && x.CheckPrint);
        }

        // ---------- Controller + Action ----------
        public async Task<bool> HasPagePermissionByControllerActionAsync(string accessCode, string controllerName, string actionName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchControllerAction(x, controllerName.Trim(), actionName?.Trim()) && x.TitleCheck);
        }

        public async Task<bool> HasAddPermissionByControllerActionAsync(string accessCode, string controllerName, string actionName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchControllerAction(x, controllerName.Trim(), actionName?.Trim()) && x.CheckAdd);
        }

        public async Task<bool> HasEditPermissionByControllerActionAsync(string accessCode, string controllerName, string actionName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchControllerAction(x, controllerName.Trim(), actionName?.Trim()) && x.CheckEdit);
        }

        public async Task<bool> HasDeletePermissionByControllerActionAsync(string accessCode, string controllerName, string actionName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchControllerAction(x, controllerName.Trim(), actionName?.Trim()) && x.CheckDelete);
        }

        public async Task<bool> HasPrintPermissionByControllerActionAsync(string accessCode, string controllerName, string actionName)
        {
            if (string.IsNullOrWhiteSpace(accessCode) || string.IsNullOrWhiteSpace(controllerName)) return false;
            var entries = await GetEntriesAsync(accessCode);
            return entries.Any(x => MatchControllerAction(x, controllerName.Trim(), actionName?.Trim()) && x.CheckPrint);
        }

        // ---------- Add OR Edit (একই action, id দেখে decide) ----------
        public async Task<bool> HasAddOrEditPermissionByControllerAsync(string accessCode, string controllerName, bool isNewRecord)
        {
            if (isNewRecord)
                return await HasAddPermissionByControllerAsync(accessCode, controllerName);

            return await HasEditPermissionByControllerAsync(accessCode, controllerName);
        }
    }
}