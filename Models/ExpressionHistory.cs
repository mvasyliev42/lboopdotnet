using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp3.Models
{
    public class ExpressionHistory
    {
        public int Id { get; set; }          // Первинний ключ
        public string Expression { get; set; } // Сам вираз, наприклад "2+2"
        public string Result { get; set; }     // Результат, наприклад "4"
        public DateTime CreatedAt { get; set; } // Дата/час обчислення
    }
}
