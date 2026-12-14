using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
namespace Pattern_Recognition
{
    class Metropolis
    {
         Random obj = new Random(); // create an object named obj of Random class
            GraphicalSetup gsetup;
          public  int[,] spin = new int[10, 10]; //if N is no. of Spin in Any ROW or COLUMN
          public   int[,] J = new int[100, 100]; //Storage of interaction inergies(J) require array of size N^2*N^2 
           public  int[,] tempspin = new int[10, 10];//Required to store random (disturbed) pattern
           public  int[,] E = new int[10, 10];
           public  int[,] tempE = new int[10, 10];
           public  int[,] tempJ = new int[100, 100];
            int N = 10,sum=0;
            public Metropolis(Form fm)
            {
                gsetup = new GraphicalSetup(fm);
            }
        //To store pattern of A
            public void Astore()
            {
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        if (i == 0)
                        {
                            if (j == 4 || j == 5)
                            {
                                spin[i, j] = 1;
                            }
                            else
                            {
                                spin[i, j] = -1;
                            }
                        }
                        else if (i == 1)
                        {
                            if (j == 3 || j == 4 || j == 5 || j == 6)
                            {
                                spin[i, j] = +1;
                            }
                            else
                            {
                                spin[i, j] = -1;
                            }
                        }
                        else if (i == 2)
                        {
                            if (j == 3 || j == 2 || j == 7 || j == 6)
                            {
                                spin[i, j] = +1;
                            }
                            else
                            {
                                spin[i, j] = -1;
                            }
                        }
                        else if (i == 3)
                        {
                            if (j == 1 || j == 2 || j == 7 || j == 8)
                            {
                                spin[i, j] = +1;
                            }
                            else
                            {
                                spin[i, j] = -1;
                            }
                        }
                        else if (i == 4)
                        {
                            if (j == 0 | j == 9)
                            {
                                spin[i, j] = -1;
                            }
                            else
                            {
                                spin[i, j] = 1;
                            }
                        }
                        else if (i == 5)
                        {
                            spin[i, j] = 1;

                        }
                        else if (i == 6)
                        {
                            if (j == 3 || j == 4 || j == 5 || j == 6)
                            {
                                spin[i, j] = -1;
                            }
                            else
                            {
                                spin[i, j] = 1;
                            }
                        }
                        else
                        {
                            if (j == 0 || j == 1 || j == 8 || j == 9)
                            {
                                spin[i, j] = +1;
                            }
                            else
                            {
                                spin[i, j] = -1;
                            }
                        }

                    }
                }
            }
            //To store pattern of B
        public void Bstore()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0 || i == 9 || i == 4 || i == 5)
                    {
                        if (j <= 1 || j >= 7)
                        {
                            spin[i, j] = -1;
                        }
                        else
                        {
                            spin[i, j] = 1;
                        }
                    }
                    else if (i >= 1 && i <= 3 || i >= 6 && i <= 8)
                    {
                        if (j == 0 || j == 1 || j == 4 || j == 5 || j == 8 || j == 9)
                        {
                            spin[i, j] = -1;
                        }
                        else
                        {
                            spin[i, j] = +1;
                        }
                    }


                }
            }
            }  //Pattern of B is Stored
               //Store pattern of H
        public void Hstore()
    {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i <=3 || i >=6)
                    {
                        if (j <= 1 || j >= 8)
                        {
                            spin[i, j] = 1;
                        }
                        else
                        {
                            spin[i, j] = -1;
                        }
                    }
                    else if (i==4 || i == 5 )
                    {
                            spin[i, j] = 1;
                    }
                }
            }
}//End of H stored
          //Store pattern of C
        public void Cstore()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0 || i == 9)
                    {
                        if (j <= 1 || j >= 8)
                        {
                            spin[i, j] = -1;
                        }
                        else
                        {
                            spin[i, j] = 1;
                        }
                    }
                    else if (i == 1 || i == 8)
                    {
                        if (j == 0 || j >= 8)
                        {
                            spin[i, j] = -1;
                        }
                        else
                        {
                            spin[i, j] = +1;
                        }
                    }
                    else if (i == 2 || i == 7)
                    {
                        if (j == 0 || j >= 4)
                        {
                            spin[i, j] = -1;
                        }
                        else
                        {
                            spin[i, j] = +1;
                        }
                    }
                    else
                    {
                        if (j == 0 || j >= 3)
                        {
                            spin[i, j] = -1;
                        }
                        else
                        {
                           // gsetup.plotter1(j, i, 20, 20);
                            spin[i, j] = +1;
                        }
                    }

                }
            }
        }//End of Cstore
        //Store pattern of robote
        public void robotestore()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0)
                    {
                        if (j == 4 || j == 5)
                        {
                            spin[i, j] = 1;
                        }
                        else
                            spin[i, j] = -1;
                    }
                    else if (i ==1)
                    {
                        if (j == 3 || j == 6)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                    else if (i ==2)
                    {
                        if (j == 3 || j == 4||j==5||j==6)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                    else if (i ==3||i==4||i==7)
                    {
                        if (j == 4 || j == 5)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                    else if (i == 5)
                    {
                        if (j == 3 || j == 4||j==5||j==6)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                     else if (i == 6)
                    {
                        if (j == 2 || j == 4||j==5||j==7)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                    else if (i == 8)
                    {
                        if (j == 3 || j == 6)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                    else if (i == 9)
                    {
                        if (j == 2 || j == 7)
                            spin[i, j] = 1;
                        else
                            spin[i, j] = -1;
                    }
                }
            }
        }
        public void Jcalculate()   //Calculating Interaction energies
        {
            for (int m1 = 0; m1 < N; m1++)
            {
                for (int n1 = 0; n1 < N; n1++)
                {
                    for (int m2 = 0; m2 < N; m2++)
                    {
                        for (int n2 = 0; n2 < N; n2++)
                        {
                            J[N * m1 + n1, N * m2 + n2] = J[N * m1 + n1, N * m2 + n2]+ spin[m1, n1] * spin[m2, n2];
                        }
                    }
                }
            }
        }
            //here end of interaction energy J calculations
            //Calculating energy
        public void Ecalculate()
        {
            for (int m1 = 0; m1 < N; m1++)
            {
                for (int n1 = 0; n1 < N; n1++)
                {
                    sum = 0;
                    for (int m2 = 0; m2 < N; m2++)
                    {
                        for (int n2 = 0; n2 < N; n2++)
                        {
                            if (N * m1 + n1 != N * m2 + n2)
                                sum = sum + J[N * m1 + n1, N * m2 + n2] * spin[m1, n1] * spin[m2, n2];
                        }
                    }
                    E[m1, n1] = -1*sum;
                }
            }
        }//End of energy Calculation
        //temperary pattern
        public void tempAstore(int x)
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0)
                    {
                        if (j == 4 || j == 5)
                        {
                            tempspin[i, j] = 1;
                        }
                        else
                        {
                            tempspin[i, j] = -1;
                        }
                    }
                    else if (i == 1)
                    {
                        if (j == 3 || j == 4 || j == 5 || j == 6)
                        {
                            tempspin[i, j] = +1;
                        }
                        else
                        {
                            tempspin[i, j] = -1;
                        }
                    }
                    else if (i == 2)
                    {
                        if (j == 3 || j == 2 || j == 7 || j == 6)
                        {
                            tempspin[i, j] = +1;
                        }
                        else
                        {
                            tempspin[i, j] = -1;
                        }
                    }
                    else if (i == 3)
                    {
                        if (j == 1 || j == 2 || j == 7 || j == 8)
                        {
                            tempspin[i, j] = +1;
                        }
                        else
                        {
                            tempspin[i, j] = -1;
                        }
                    }
                    else if (i == 4)
                    {
                        if (j == 0 | j == 9)
                        {
                            tempspin[i, j] = -1;
                        }
                        else
                        {
                            tempspin[i, j] = 1;
                        }
                    }
                    else if (i == 5)
                    {
                        tempspin[i, j] = 1;

                    }
                    else if (i == 6)
                    {
                        if (j == 3 || j == 4 || j == 5 || j == 6)
                        {
                            tempspin[i, j] = -1;
                        }
                        else
                        {
                            tempspin[i, j] = 1;
                        }
                    }
                    else
                    {
                        if (j == 0 || j == 1 || j == 8 || j == 9)
                        {
                            tempspin[i, j] = +1;
                        }
                        else
                        {
                            tempspin[i, j] = -1;
                        }
                    }

                }
            }
            double r2;
            for (int k = 0; k < x; k++)
            {
                int i = obj.Next(0, 10);
                int j = obj.Next(0, 10);
                r2 = obj.NextDouble();
                if (r2 < 0.5)
                {
                    tempspin[i, j] = 1;
                }
                else
                {
                    tempspin[i, j] = -1;
                }
            }
        }
            //temperary pattern
       public void tempBstore(int x)
       {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0 || i == 9 || i == 4 || i == 5)
                    {

                        if (j <= 1 || j >= 7)
                        {
                            tempspin[i, j] = -1;
                        }
                        else
                        {
                            tempspin[i, j] = 1;
                        }
                    }
                    else if (i >= 1 && i <= 3 || i >= 6 && i <= 8)
                    {
                        if (j == 0 || j == 1 || j == 4 || j == 5 || j == 8 || j == 9)
                        {
                            tempspin[i, j] = -1;
                        }
                        else
                        {
                            tempspin[i, j] = +1;
                        }
                    }
                }//end of j loop
            }//End of i loop
            double r2;
            for (int k =0; k < x; k++)
            {
                int i=obj.Next(0,10); // the method Next() is a part of Random class in the .NET framework. 
                int j=obj.Next(0,10); // this command will generate random integer from 0 to 9(2nd parameter - 1). 0 included.
                    r2 = obj.NextDouble(); // generate a random floating point number between 0 and 1.
                    if (r2 < 0.5)
                    {
                        tempspin[i,j] = 1;
                    }
                    else
                    {
                        tempspin[i, j] = -1;
                    }
            }
       }//End of tempBstore
        //temp H store
       public void tempHstore(int x)
       {
           for (int i = 0; i < 10; i++)
           {
               for (int j = 0; j < 10; j++)
               {
                   if (i <= 3 || i >= 6)
                   {
                       if (j <= 1 || j >= 8)
                       {
                           tempspin[i, j] = 1;
                       }
                       else
                       {
                           tempspin[i, j] = -1;
                       }
                   }
                   else if (i == 4 || i == 5)
                   {
                       tempspin[i, j] = 1;
                   }
               }
           }
           double r2;
           for (int k = 0; k < x; k++)
           {
               int i = obj.Next(0, 10);
               int j = obj.Next(0, 10);
               r2 = obj.NextDouble();
               if (r2 < 0.5)
               {
                   tempspin[i, j] = 1;
               }
               else
               {
                   tempspin[i, j] = -1;
               }
           }
       }//End of tempHstore store
        //temp C store
        public void tempCstore(int x)
       {
           for (int i = 0; i < 10; i++)
           {
               for (int j = 0; j < 10; j++)
               {
                   if (i == 0 || i == 9)
                   {
                       if (j <= 1 || j >= 8)
                       {
                           tempspin[i, j] = -1;
                       }
                       else
                       {
                           tempspin[i, j] = 1;
                       }
                   }
                   else if (i == 1 || i == 8)
                   {
                       if (j == 0 || j >= 8)
                       {
                           tempspin[i, j] = -1;
                       }
                       else
                       {
                           tempspin[i, j] = +1;
                       }
                   }
                   else if (i == 2 || i == 7)
                   {
                       if (j == 0 || j >= 4)
                       {
                           tempspin[i, j] = -1;
                       }
                       else
                       {
                           tempspin[i, j] = +1;
                       }
                   }
                   else
                   {
                       if (j == 0 || j >= 3)
                       {
                           tempspin[i, j] = -1;
                       }
                       else
                       {
                           tempspin[i, j] = +1;
                       }
                   }

               }
           }
           double r2;
           for (int k = 0; k < x; k++)
           {
               int i = obj.Next(0, 10);
               int j = obj.Next(0, 10);
               r2 = obj.NextDouble();
               if (r2 < 0.5)
               {
                   tempspin[i, j] = 1;
               }
               else
               {
                   tempspin[i, j] = -1;
               }
           }
       }//End of tempCstore store
        //Store pattern of temp robote
        public void temprobotestore(int x)
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0)
                    {
                        if (j == 4 || j == 5)
                        {
                            tempspin[i, j] = 1;
                        }
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 1)
                    {
                        if (j == 3 || j == 6)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 2)
                    {
                        if (j == 3 || j == 4 || j == 5 || j == 6)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 3 || i == 4 || i == 7)
                    {
                        if (j == 4 || j == 5)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 5)
                    {
                        if (j == 3 || j == 4 || j == 5 || j == 6)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 6)
                    {
                        if (j == 2 || j == 4 || j == 5 || j == 7)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 8)
                    {
                        if (j == 3 || j == 6)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                    else if (i == 9)
                    {
                        if (j == 2 || j == 7)
                            tempspin[i, j] = 1;
                        else
                            tempspin[i, j] = -1;
                    }
                }
            }
            double r2;
            for (int k = 0; k < x; k++)
            {
                int i = obj.Next(0, 10);
                int j = obj.Next(0, 10);
                r2 = obj.NextDouble();
                if (r2 < 0.5)
                {
                    tempspin[i, j] = 1;
                }
                else
                {
                    tempspin[i, j] = -1;
                }
            }
        }
        //end of temp robote store
        public void ERandCalculate()
        {
            
            for (int m1 = 0; m1 < N; m1++)
            {
                for (int n1 = 0; n1 < N; n1++)
                {
                    int sum = 0;
                    for (int m2 = 0; m2 < N; m2++)
                    {
                        for (int n2 = 0; n2 < N; n2++)
                        {
                            if (N * m1 + n1 != N * m2 + n2)
                                sum = sum + J[N * m1 + n1, N * m2 + n2] * tempspin[m1, n1] * tempspin[m2, n2];
                        }
                    }
                    tempE[m1, n1] = -sum;
                }
            }
        }//End of ERandCalculate
    }
}
