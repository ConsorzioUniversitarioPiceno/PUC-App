using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Services
{
    public interface IMapOpener
    {
        Task OpenAsync(double? latitude, double? longitude, string? label = null);
    }
}
