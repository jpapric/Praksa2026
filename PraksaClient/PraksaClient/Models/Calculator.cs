using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraksaClient.Models
{
    public class Calculator
    {
        public double Calculate(string expression)
        {
            var result = new DataTable().Compute(expression, null);
            return Convert.ToDouble(result);
        }
    }
}
