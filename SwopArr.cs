using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsPro
{
    internal class SwopArr<T>
    {
        T[] Arr;
        public SwopArr(T[] arr)
        {
            Arr=arr;
        }

        public void Swap(int ind1, int ind2)
        {

            for(int i=0; i<Arr.Length; i++)
            {
                if(ind1>= 0 &&  ind1 <= Arr.Length-1
                    && ind2>=Arr.Length-1)
                {  
                T temp= Arr[ind1];
                Arr[ind1] = Arr[ind2];
                Arr[ind2] = temp;
                }
               
            }

        }
    }
}
