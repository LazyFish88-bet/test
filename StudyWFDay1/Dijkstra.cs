using System.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata;


namespace StudyWFDay1
{
    public partial class Dijkstra : Form
    {
        static void Dijsktra(int n, int s, List<List<Edge>> E, long[] D, int[] trace)
        {
            //khởi tạo D
            for (int i = 0; i < n; i++)
            {
                D[i] = long.MaxValue;
                trace[i] = -1;
            }
            D[s] = 0;

            //Khởi tạo P[] = false 
            bool[] P = new bool[n];


            for (int i = 0; i < n; i++)
            {
                //Tìm đỉnh có trọng số min
                int index = -1;
                long value = long.MaxValue;
                for (int j = 0; j < n; j++)
                {
                    if (D[j] < value && P[j] == false)
                    {
                        index = j;
                        value = D[j];
                    }
                }

                //Nếu index không được gán
                if (index == -1) break;


                //Gán biến và đánh dấu
                int u = index;
                P[u] = true;
                foreach (Edge x in E[u])
                {
                    int v = x.v;
                    long w = x.w;
                    if (D[v] > D[u] + w)
                    {
                        D[v] = D[u] + w;
                        trace[v] = u;
                    }
                }

            }

        }
        public class Edge
        {
            public int v;
            public long w;
            public Edge(int v, long w)
            {
                this.v = v;
                this.w = w;
            }
        }
        public Dijkstra()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void StartProgram_Click(object sender, EventArgs e)
        {
            int n = 7;
            int s = 0;

            //Khởi tạo từng danh sách các điếm đến 
            List<List<Edge>> E = new List<List<Edge>>();
            for (int i = 0; i < n; i++)
            {
                E.Add(new List<Edge>());
            }

            int[,] EdgesData = {
                { 0, 2, 7 }, { 0, 1, 1 }, { 0, 3, 4 },
                { 2, 5, 8 }, { 5, 3, 3 }, { 4, 5, 6 },
                { 1, 4, 3 }, { 2, 4, 3 }
            };

            //Khởi tạo và gán các điểm đến
            for (int i = 0; i < EdgesData.GetLength(0); i++)
            {
                int u = EdgesData[i, 0];
                int v = EdgesData[i, 1];
                long w = EdgesData[i, 2];
                if (u < n) E[u].Add(new Edge(v, w));
            }

            //khởi tạo D: khoảng cách min từ điểm đầu đến vị trí đó
            long[] D = new long[n];
            //Khởi tạo trace để truy vết
            int[] trace = new int[n];

            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            string StartPosition = StartInputBox.Text;
            string EndPosition = EndInputBox.Text;
            int start = int.Parse(StartPosition);
            //int end=int.Parse(EndPosition);
            //MessageBox.Show("Đường đi từ " + StartPosition+ " đến " + EndPosition);
            Dijsktra(n, start, E, D, trace);
            string show = "Khoang cach tu dinh " + s + ":\n";
            for (int i = 0; i < n; i++)
            {
                string dist = (D[i] == long.MaxValue) ? "INF" : D[i].ToString();
                show += "Đỉnh " + i + " -> " + dist + "\n";
            }
            KETQUA.Text = show;

        }

        private void Start_TextChanged(object sender, EventArgs e)
        {

        }

        private void System(object sender, EventArgs e)
        {

        }

        
    }
}
