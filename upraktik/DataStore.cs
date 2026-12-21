using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace upraktik
{
    public static class DataStore
    {
        public static List<User> Users { get; } = new List<User>
        {
            new User { Login = "user",  Password = "1234",  Role = "user"  },
            new User { Login = "admin", Password = "admin", Role = "admin" },
            new User { Login = "ivan",  Password = "1111",  Role = "user"  },
            new User { Login = "masha", Password = "2222",  Role = "user"  }
        };

        public static List<Review> Reviews { get; } = new List<Review>
        {
            new Review { ClientLogin = "user",  SpeedRating = 5, QualityRating = 5, Comment = "Быстро и вежливо" },
            new Review { ClientLogin = "user",  SpeedRating = 4, QualityRating = 4, Comment = "Хорошо, но ждал" },
            new Review { ClientLogin = "user",  SpeedRating = 2, QualityRating = 3, Comment = "Долго оформляли" },

            new Review { ClientLogin = "ivan",  SpeedRating = 4, QualityRating = 5, Comment = "Всё понравилось" },
            new Review { ClientLogin = "ivan",  SpeedRating = 5, QualityRating = 5, Comment = "Отличный сервис" },

            new Review { ClientLogin = "masha", SpeedRating = 5, QualityRating = 4, Comment = "Очень быстро" },
            new Review { ClientLogin = "masha", SpeedRating = 3, QualityRating = 4, Comment = "Нормально" },
        };
    }
}