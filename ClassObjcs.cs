using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsPro
{
    internal class ClassObjcs<T>
    {
        private T obj;
        public ClassObjcs(T obj)
        {
            this.obj = obj;
        }
        public T GetObj() {return obj;}   
    }
  
}
