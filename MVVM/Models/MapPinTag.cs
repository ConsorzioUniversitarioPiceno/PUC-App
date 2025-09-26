using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public enum PinCategory
    {
        Attivita,
        Evento
    }
    public sealed class MapPinTag
    {
        public PinCategory Category { get; init; }
        public string Id { get; init; } = "";
    }
}
