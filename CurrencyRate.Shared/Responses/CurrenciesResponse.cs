using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyRate.Shared.Responses
{
    public class CurrenciesResponse
    {
        public List<CurrencyResponse> Currencies { get; set; } = [];
    }

    public class CurrencyResponse
    {
        public string Name { get; set; } = string.Empty;
        public decimal Rate { get; set; }
    }
}
