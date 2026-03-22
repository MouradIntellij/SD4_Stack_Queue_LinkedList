using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD4_Lib
{
    public interface IStackDynamicInterface<T> : IStack<T>
    {
        /// <summary>Capacité actuelle du tableau interne (redimensionné automatiquement).</summary>
        int Capacity { get; }
    }
}
