using qrcoded.Classes;

namespace qrcoded.Services
{
    public class DailyDbUpdateService : BackgroundService
    {
        // интерфейс, который будет работать если в program сделан addHttpClient(),
        private IHttpClientFactory _http;

        private IServiceScopeFactory _scope;
        public DailyDbUpdateService(IHttpClientFactory _http, IServiceScopeFactory _scope)
        {
            //клиент для обращения к апи
            this._http = _http;
            // область, откуда будет браться appDbContext
            this._scope = _scope;
        }
        // cancToken - прерывающий выполнение метода после остановки программы
        protected override async Task ExecuteAsync(CancellationToken cancToken) {
            while (!cancToken.IsCancellationRequested)
            {
                // периодичность в 1ч (ровно в 13:00, 14:00 и т.д) 
                var now = DateTime.Now;
                var nextrun = now.Date.AddHours(now.Hour+1);
                var delay = DateTime.Now.AddHours(1) -DateTime.Now;

                //откладываем выполнение
                try
                {
                    await Task.Delay(delay, cancToken);
                }
                catch (OperationCanceledException) { break; }

                //берем уже зарегистрированный контекст
                var db = _scope.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();
                try
                {
                    var client = _http.CreateClient();
                    client.PostAsync("https://localhost:7156/api/DbUpdate/GetDataFromTables", null, cancToken);
                    
                    db.Logs.Add(new common.Models.Log { Action = "  Обновление", DateOfAction = DateTime.Now,
                        Description = $"обновление users и objects прошло успешно"
                    });
                }
                catch(Exception ex)
                {
                    db.Logs.Add(new common.Models.Log { Action = "ОШИБКА ОБНОВЛЕНИЯ", DateOfAction = DateTime.Now,
                        Description = $"произошла ошибка обновления users и objects {ex.Message}" });
                }
                finally
                {
                    db.SaveChanges();
                }
            }
        }
    }
}
