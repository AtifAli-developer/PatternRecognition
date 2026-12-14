using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
namespace Pattern_Recognition
{
    class GraphicalSetup
    {
       public Graphics gg;
        public Pen p1;
        public SolidBrush b1, b2;
        public Font f1;
        public float ox, oy;
        public GraphicalSetup(Form f)
        {
            gg = f.CreateGraphics();
            p1 = new Pen(Color.Red);
            b1 = new SolidBrush(Color.Red);
            b2 = new SolidBrush(Color.Black);
            f1 = new Font("arial", 16);
            ox = f.ClientSize.Width / 2;
            oy = f.ClientSize.Height / 2;
        }
        public void DrawAxes(float xlen, float ylen, String xlabel, String ylabel)
        {
            gg.DrawLine(p1, ox - xlen, oy, ox + xlen, oy);
            gg.DrawLine(p1, ox, oy + ylen, ox, oy - ylen);
            gg.DrawString(xlabel, f1, b1, ox + xlen / 4, oy + 10);
            gg.DrawString(ylabel, f1, b1, ox - 70, oy - ylen / 2);
        }
        public void plotter1(float xvar, float yvar, int xscalefactor, int yscalefactor)
        {
            //gg.FillEllipse(b1, ox + xvar * xscalefactor, oy - yvar * yscalefactor, 2, 2);
            gg.DrawString("+", f1, b1, ox + xvar * xscalefactor, oy + yvar * yscalefactor);
        }
        public void eraser(float xvar, float yvar, int xscalefactor, int yscalefactor)
        {
            gg.FillEllipse(b2, ox + xvar * xscalefactor, oy - yvar * yscalefactor, 5, 5);
        }
        public void plotter2(float xvar, float yvar, int xscalefactor, int yscalefactor)
        {
            //gg.FillEllipse(b2, ox + xvar * xscalefactor, oy - yvar * yscalefactor, 2, 2);
            gg.DrawString("", f1, b1, ox + xvar*xscalefactor, oy + yvar*yscalefactor);
        }
        public void plotter3(float xvar, float yvar, int xscalefactor, int yscalefactor)
        {
            gg.FillEllipse(b1, ox + xvar * xscalefactor, oy - yvar * yscalefactor, 4, 4);
        }
    } 
}
