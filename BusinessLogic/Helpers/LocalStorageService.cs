using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Helpers
{
    public class LocalStorageService
    {
        private const string StorageKey = "authentication-token";
        public async Task<string> GetToken() => await LocalStorageService.GetItemAsStringAsync(StorageKey);
        public async Task SetToken(string item) => await LocalStorageService.SetItemAsStringAsync(StorageKey, item);
        public async Task RemoveToken() => await LocalStorageService.RemoveItemAsStringAsync(StorageKey);
    }
}
