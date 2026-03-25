namespace Verifica_matrici_fila_A
{
    internal class Program
    {
        static bool esA(int[,]M1)
        {
            int[,] A=new int[4,4];
            for(int i = 0; i < M1.GetLength(0); i++)
            {
                for (int j = 0; j < M1.GetLength(1); j++)
                {
                    if (M1[i,j] == M1[i+1,j])
                    {
                        return true;
                    }
                }
                
            }
            return false;
      
        }

        static void esB(int[,] M2)
        {
            for(int i = 0;i < M2.GetLength(0);i++)
            {
                for (int j=0; j < M2.GetLength(1);i++)
                {
                    if (M2[i, j] == 1)
                    {
                        Console.WriteLine ("L uno si trova a " + i + " e " + j);
                    }
                    else
                    {
                        Console.WriteLine("Non trovato");
                    }
                    
                }
            }
        }

        static int esC(int[,] M3)
        {
            for(int i=0; i < M3.GetLength(0);i++)
            {
                for(int j=0; j < M3.GetLength(1);j++)
                {
                    
                }
            }
        }


        static void Main(string[] args)
        {
            int[,] M1 = { { 0, 1, 1, 1 }, { 1, 1, 0, 0 }, { 1, 1, 1, 1 }, { 0, 1, 1, 1 } };
            Console.WriteLine(esA(M1));
            int[,] M2 = { { 0, 0, 0, 0, 0 }, { 0, 0, 1, 0, 0 }, { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0 } };
            esB(M2);
            string[,] M3 = { { "M", "U", "T", "U", "S" }, { "D", "E", "D", "I", "T" }, { "N", "O", "M", "E", "N" }, { "C", "O", "C", "I", "S" } };

        }
    }
}
