using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upraktik
{
    // Один отзыв клиента о сервисе
    public class Review
    {
        public string ClientLogin { get; set; } // кто оставил
        public int SpeedRating { get; set; } // скорость обслуживания 1..5
        public int QualityRating { get; set; } // качество обслуживания 1..5
        public string Comment { get; set; } // текстовый отзыв
    }
}