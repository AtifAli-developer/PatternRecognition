// Records reference results from the original Windows Forms code in /legacy.
// Compiled by record.ps1 with the .NET Framework compiler, so this file is limited to C# 5.
using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Pattern_Recognition
{
    static class Recorder
    {
        public static int DamageSeed, NoiseSeed;
        static StringBuilder stages, energies;
        static uint weightHash;
        static int count;

        // record.ps1 puts this call where the original code calls Thread.Sleep(2000).
        public static void Snap(Metropolis met)
        {
            if (count == 0)
            {
                weightHash = 2166136261;
                unchecked { foreach (int v in met.J) weightHash = (weightHash ^ (uint)v) * 16777619; }
            }
            else
            {
                // The original has not calculated any energy at stage 0, so energies start at sweep 1.
                energies.Append(count > 1 ? ",[" : "[");
                for (int i = 0; i < 100; i++) energies.Append(i > 0 ? "," : "").Append(met.tempE[i / 10, i % 10]);
                energies.Append("]");
            }
            stages.Append(count > 0 ? ",\"" : "\"");
            for (int i = 0; i < 100; i++) stages.Append(met.tempspin[i / 10, i % 10] == 1 ? '+' : '.');
            stages.Append("\"");
            count++;
        }

        [STAThread]
        static void Main(string[] args)
        {
            bool damaged = args[1] == "damaged";
            string[] names = { "B", "H", "C", "A", "Robot" };
            MethodInfo click = typeof(Form1).GetMethod("button1_Click", BindingFlags.NonPublic | BindingFlags.Instance);
            StringBuilder json = new StringBuilder("[\n");
            bool first = true;
            foreach (int noise in new int[] { 0, 20, 50 })
                for (int p = 1; p <= 5; p++)
                    for (int s = 0; s < 8; s++)
                    {
                        NoiseSeed = 1000 * p + noise * 10 + s;
                        DamageSeed = 500000 + NoiseSeed;
                        stages = new StringBuilder(); energies = new StringBuilder(); count = 0;
                        using (Form1 form = new Form1())
                        {
                            Box(form, "textBox1").Text = noise.ToString();
                            Box(form, "textBox2").Text = p.ToString();
                            click.Invoke(form, new object[] { null, EventArgs.Empty });
                        }
                        json.Append(first ? "" : ",\n");
                        first = false;
                        json.AppendFormat("{{\"pattern\":\"{0}\",\"noise\":{1},\"noiseSeed\":{2},\"damage\":{3},\"damageSeed\":{4},\"weightHash\":{5},\"stages\":[{6}],\"energies\":[{7}]}}",
                            names[p - 1], noise, NoiseSeed, damaged ? 9000 : 0, DamageSeed, weightHash, stages, energies);
                    }
            File.WriteAllText(args[0], json.Append("\n]\n").ToString());
        }

        static TextBox Box(Form1 form, string name)
        {
            return (TextBox)typeof(Form1).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form);
        }
    }
}