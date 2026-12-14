using System;
using System.Collections.Generic;
using System.Text;

namespace Maktabty.DataAccess.DbInitializer
{
    public interface IDbInitializer
    {
        Task InitializeAsync();
    }
}
