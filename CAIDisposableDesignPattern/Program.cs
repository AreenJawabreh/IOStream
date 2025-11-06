namespace CAIDisposableDesignPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            //1-not recommended
            //CurrencyService currencyService = new CurrencyService();
            //var result=currencyService.GetCurrencies();
            //Console.WriteLine(result);
            //2-recommended
            //CurrencyService currencyService = null;
            //try {
            //    currencyService = new CurrencyService();
            //    var result = currencyService.GetCurrencies();
            //    Console.WriteLine(result);
            //} 
            //catch (Exception ex) { 
            //    Console.WriteLine(ex.Message);
            //} 
            //finally {
            //    currencyService?.Dispose();
            //}
            //3- more recommended
            //using (CurrencyService currencyService = new CurrencyService())
            //{
            //    var result = currencyService.GetCurrencies();
            //    Console.WriteLine(result);
            //}
            //4- using with out blocks
            using CurrencyService currencyService = new CurrencyService();
            
                var result = currencyService.GetCurrencies();
                Console.WriteLine(result);
            
            Console.ReadKey();
        }
    }
    class CurrencyService:IDisposable
    {
        private readonly HttpClient httpClient;
        private bool _disposed=false;

        public CurrencyService() {
            httpClient = new HttpClient();
        }
        ~CurrencyService()
        {
            Dispose(false);
        }
        protected virtual void Dispose(bool disposing) { 
            if (_disposed) return;
            if (disposing)
            {
                httpClient.Dispose();
            }
            _disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
            
        }

        public string GetCurrencies()
        {
            string url = "https://www.coinbase.com/api/v2/currencies";
            var result= httpClient.GetStringAsync(url).Result;
            return result;
        }
    }
}
