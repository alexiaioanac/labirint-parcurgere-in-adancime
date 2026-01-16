using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labirint_parcurgere_in_adancime
{
    internal class Program
    {
        static int l = 6;
        static int c = 6;
        static int[,] a = 
        {
            {1,1,1,1,1,0},
            {1,0,1,0,1,0},
            {1,1,1,0,1,1},
            {0,0,1,1,0,0},
            {0,0,0,1,1,1},
            {1,0,0,0,0,0}
        };
        static int n; //nr de noduri al arborelui= 6*6
        static int[,] m; //matricea de adiacenta
        static int[] v; //vector de vizitare
        static int x;//nodul de plecare
        static int y;//nodul de iesire
        static int[] D;//vector in care scriem nodurile parcurse?
        static void Main(string[] args)
        {
           n = l*c;
           m=new int[n,n];
           v=new int[n];
            D = new int[n];
            x = 0;
            y = 4*c +5;

            Graf();

            if (f(x, y, 0))
            {
                for (int i = 0; i <= n - 1; i++)
                {
                    Console.Write(D[i] + " ");
                    if (D[i] == y)
                        break;
                }
                Console.WriteLine();

                Console.WriteLine("\nDrum gasit (coordonate):");
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"[{D[i] / c},{D[i] % c}] ");
                    if (D[i] == y) break;
                }
                Console.WriteLine();
            }
            else
                Console.Write("nu se ajunge la iesire");
        }

       static bool f(int x, int y, int p)
        {
            v[x] = 1;
            D[p] = x;
            if(x==y)
                return true;
            for(int i=0;i<n;i++)
            {
                if (m[x,i]==1 && v[i]==0) //daca exista drum si nu e vizitat
                {
                    if(f(i,y,p+1))
                        return true;
                }
            }
            return false;
        }

        static void Graf()
        {
            for(int i=0;i<l; i++) 
                for(int j=0;j<c;j++)
                {
                    if(a[i,j]==1)
                    {
                        //sus
                        int nod = i * c + j;

                        if (i > 0 && a[i - 1, j] == 1)
                            m[nod, nod - c] = 1;

                        //jos
                        if (i < c - 1 && a[i + 1, j] == 1)
                            m[nod, nod + c] = 1;

                        //stanga
                        if (j > 0 && a[i, j - 1] == 1)
                            m[nod, nod - 1] = 1;

                        //dreapta
                        if (j < c - 1 && a[i, j + 1] == 1)
                            m[nod, nod + 1] = 1;
                    }

                }
        }
    }
}
