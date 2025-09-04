using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace MyApp.Shared
{
    public abstract class BaseFormComponent : ComponentBase, IDisposable
    {
        [Inject] protected ILogger<BaseFormComponent> Logger { get; set; } = default!;
        [Inject] protected MyDbContext DbContext { get; set; } = default!;

        protected string? ErrorMessage { get; set; }
        protected bool IsBusy { get; set; }

        protected async Task ExecuteSafeAsync(Func<Task> action)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = null;
                StateHasChanged(); // 觸發 UI 更新 (顯示 Spinner)

                await action();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "發生錯誤");
                ErrorMessage = "處理過程發生錯誤，請稍後再試";
            }
            finally
            {
                IsBusy = false;
                StateHasChanged(); // 更新 UI (隱藏 Spinner)
            }
        }

        public void Dispose()
        {
            // DbContext 由 DI 管理，不要手動 Dispose
        }
    }
}
