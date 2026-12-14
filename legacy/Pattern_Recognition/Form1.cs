using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pattern_Recognition
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Refresh();
            Random obj = new Random();
            GraphicalSetup gsetup = new GraphicalSetup(this);
            Metropolis met = new Metropolis(this);
            int x = int.Parse(textBox1.Text);
            int y = int.Parse(textBox2.Text);
            int M = 5,N=10;//Number of stored Patterns
            met.Bstore();//store B pattern
            met.Jcalculate();//Calculate interactin energy J of this pattern
            met.Cstore();//store C pattern
            met.Jcalculate();//Calculate interactin energy J of this pattern and add it into previously stored J values
            met.Hstore();//store H pattern
            met.Jcalculate();//Calculate interactin energy J of this pattern and add it into previously stored J values
            met.Astore();//store A pattern
            met.Jcalculate();//Calculate interactin energy J of this pattern and add it into previously stored J values
            met.robotestore();//store robote pattern
            met.Jcalculate();//Calculate interactin energy J of this pattern and add it into previously stored J values
            //Divide J by number of stored patterns
            for (int m1 = 0; m1 < N; m1++)
            {
                for (int n1 = 0; n1 < N; n1++)
                {
                    for (int m2 = 0; m2 < N; m2++)
                    {
                        for (int n2 = 0; n2 < N; n2++)
                        {
                            met.J[N * m1 + n1, N * m2 + n2] = met.J[N * m1 + n1, N * m2 + n2] / M;
                        }
                    }
                }
            }
            // To demage the neurons, we replace values of memory J Indices by 0 value.
          //  for (int i = 0; i < 9000; i++)
          //  {
           //     met.J[obj.Next(0, 100), obj.Next(0, 100)] = 0;
          //  }
           // met.Ecalculate();
           if(y==1)
            met.tempBstore(x);
           if (y == 2)
               met.tempHstore(x);
           if (y == 3)
               met.tempCstore(x);
           if (y == 4)
               met.tempAstore(x);
           if (y == 5)
               met.temprobotestore(x);
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (met.tempspin[i, j] == -1)
                        gsetup.plotter2(j, i, 20, 20);
                    if (met.tempspin[i, j] == 1)
                        gsetup.plotter1(j, i, 20, 20);           
                }
            }
            System.Threading.Thread.Sleep(2000);
            met.ERandCalculate();
          
            int E1, E2,sum=0;
           // //Monte carlo algorithm       
            this.Refresh();
            for (int k = 0; k <3; k++)//loop for desired no. of monte carlo sweeps
            {
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        E1 = met.tempE[i, j];
                        met.tempspin[i, j] = met.tempspin[i, j] * -1;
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
                                            sum = sum + met.J[N * m1 + n1, N * m2 + n2] * met.tempspin[m1, n1] * met.tempspin[m2, n2];
                                    }
                                }
                                met.tempE[m1, n1] = -sum;
                            }
                        }               
                        E2 = met.tempE[i, j];
                        int Eflip = E2 - E1;
                        if (Eflip >= 0)
                        {
                            met.tempspin[i, j] = met.tempspin[i, j] * -1;
                        }
                    }//end of j loop
                }//end of i loop
               // Display the pattern after each sweep within the loop of no. of sweeps k.
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        if (met.tempspin[i, j] == 1)
                        {
                            gsetup.plotter1(j, i, 20, 20);
                        }
                        if (met.tempspin[i, j] == -1)
                        {
                            gsetup.plotter2(j, i, 20, 20);
                        }
                    }
                }//one sweep completed
               System.Threading.Thread.Sleep(2000);
                if(k!=3-1)
               this.Refresh();
            }//All sweeps completed

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Refresh();
        }
            
        }
    }
