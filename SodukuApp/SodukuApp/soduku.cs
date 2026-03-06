using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SodukuApp
{
    class Soduku
    {
        private string[,] soduku = {{"5","1","*","*","7","*","*","*","*"},
                            {"*","*","*","*","*","*","8","*","*"},
                            {"*","4","*","2","*","*","*","9","1"},
                            {"*","*","*","3","*","*","6","*","*"},
                            {"*","8","*","*","*","*","2","*","*"},
                            {"4","*","*","*","*","5","*","8","3"},
                            {"*","9","*","1","*","*","*","3","4"},
                            {"*","*","*","*","*","*","*","*","6"},
                            {"*","*","1","*","*","2","*","*","*"},};

        private string[,] soloution = {{"5","1","*","*","7","*","*","*","*"},
                            {"*","*","*","*","*","*","8","*","*"},
                            {"*","4","*","2","*","*","*","9","1"},
                            {"*","*","*","3","*","*","6","*","*"},
                            {"*","8","*","*","*","*","2","*","*"},
                            {"4","*","*","*","*","5","*","8","3"},
                            {"*","9","*","1","*","*","*","3","4"},
                            {"*","*","*","*","*","*","*","*","6"},
                            {"*","*","1","*","*","2","*","*","*"},};

        public Soduku()
        {
            //soloution = soduku;
            generate();

        }

        public string[,] getSoduku()
        {
            return soduku;
        }

        public string[,] getSoloution()
        {
            Solve();
            return soloution;
        }

        public void display()
        {
            //Console.Clear();
            for (int i = 0; i < soduku.GetLength(0); i++)
            {
                for (int j = 0; j < soduku.GetLength(1); j++)
                {


                    Console.Write($"{soduku[i, j]}|");


                }
                Console.WriteLine("");
            }
        }

        

        public void generate()
        {
            int count = 0;
            int num, column, row;
            Random rnd = new Random();
            for (int i = 0; i < soduku.GetLength(0); i++)
            {
                for (int j = 0; j < soduku.GetLength(1); j++)
                {
                    soduku[i, j] = "*";
                }
            }
            while (count < 40)
            {
                num = rnd.Next(1, 10);
                column = rnd.Next(0, 9);
                row = rnd.Next(0, 9);
                if (Valid(Convert.ToString(num), row, column))
                {
                    soduku[row, column] = Convert.ToString(num);
                    count++;
                }
            }
            soloution = soduku;
            if (!Solve())
                generate();
            else
                removeElements();
           // display();
        }

        public void removeElements()
        {
            
            Random rnd = new Random();
            for (int i = 0; i < soduku.GetLength(0); i++)
            {
                for (int j = 0; j < soduku.GetLength(1); j++)
                {

                    if (rnd.Next(0, 2) == 0)
                    {

                        //soduku = soloution;
                        soduku[i, j] = "*";
                        //Console.WriteLine(soduku[i, j]);
                        //display();
                    }
                }
            }

        }
        public bool rowCheck(string num, int row)
        {
            for (int i = 0; i < soloution.GetLength(1); i++)
            {
                if (soloution[row, i] == num)
                {
                    return true;
                }
            }
            return false;
        }
        public bool columnCheck(string num, int column)
        {
            for (int i = 0; i < soloution.GetLength(0); i++)
            {
                if (soloution[i, column] == num)
                {
                    return true;
                }
            }
            return false;
        }

        public bool BoxCheck(string num, int row, int column)
        {
            int r = row - row % 3;
            int c = column - column % 3;
            for (int i = r; i < r + 3; i++)
            {
                for (int j = c; j < c + 3; j++)
                {
                    if (soloution[i, j] == num)
                    {
                        return true;
                    }
                }

            }
            return false;
        }

        public bool Valid(string num, int row, int column)
        {
            if (!columnCheck(num, column) && !rowCheck(num, row) && !BoxCheck(num, row, column))
            {
                return true;
            }
            return false;
        }

        public bool Solve()
        {
            //bool valid = false;

            for (int i = 0; i < soloution.GetLength(0); i++)
            {
                for (int j = 0; j < soloution.GetLength(1); j++)
                {
                    if (soloution[i, j] == "*")
                    {
                        for (int k = 1; k < 10; k++)
                        {
                            if (Valid(Convert.ToString(k), i, j))
                            {
                                //display();
                                soloution[i, j] = Convert.ToString(k);
                                if (Solve())
                                {
                                    return true;
                                }
                                else
                                {
                                    soloution[i, j] = "*";
                                }
                            }
                            
                        }
                       

                        
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
