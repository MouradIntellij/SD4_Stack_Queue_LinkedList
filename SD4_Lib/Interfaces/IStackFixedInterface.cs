
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD4_Lib
{
    public interface IStackFixedInterface<T> : IStack<T>
    {
        /// <summary>Indique si la pile a atteint sa capacité maximale.</summary>
        bool IsFull { get; }

        /// <summary>Capacité maximale fixe de la pile.</summary>
        int Capacity { get; }
    }
}
