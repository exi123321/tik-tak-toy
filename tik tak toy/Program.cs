using System.Data.Common;

internal class Program
{
    static void Print(int[,] m)
    {
        for (int row = 0; row < m.GetLength(0); row++)
        {
            for (int col = 0; col<m.GetLength(1);col++)
            {
                Console.Write(m[row,col]);
            }
            Console.WriteLine();
        }

    }
    static bool Move(int row, int col, int[,] m,int user)
    {
        if (m[row,col] == 0)
        {
            m[row, col] = 1;
            return true;
        }
        return false;
        
    }
    private static void Main(string[] args)
    {
        int user = 1;
        int[,] field = new int[3,3];
        Print(field);
        Console.Write("Введите номер строки и столаца для хода (нумерация с 1)");
        string[] s = Console.ReadLine().Split();
        int row = Convert.ToInt32(s[0]) -1 ,col = Convert.ToInt32(s[1]) - 1;
        if (Move(row,col,field,user))
        {
            Print(field);
            Console.Write("Введите номер строки и столаца для хода (нумерация с 1)");
            s = Console.ReadLine().Split();
            row = Convert.ToInt32(s[0])- 1;
            row = Convert.ToInt32(s[0])- 1;
            user = user == 1 ? 2 : 1;
        }
        

    }
}