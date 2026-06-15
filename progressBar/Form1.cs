using System;
using System.Threading;
using System.Windows.Forms;

namespace progressBar
{
    public partial class Form1 : Form
    {
        ManualResetEvent event_for_suspend1 = new ManualResetEvent(true);
        ManualResetEvent event_for_stop1 = new ManualResetEvent(false);

        ManualResetEvent event_for_suspend2 = new ManualResetEvent(true);
        ManualResetEvent event_for_stop2 = new ManualResetEvent(false);

        ManualResetEvent event_for_suspend3 = new ManualResetEvent(true);
        ManualResetEvent event_for_stop3 = new ManualResetEvent(false);


        public SynchronizationContext uiContext;

        public Form1()
        {
            InitializeComponent();
            uiContext = SynchronizationContext.Current;
        }

        private void ThreadFunk()
        {
            try
            {
                Thread t = Thread.CurrentThread;
                Random rnd = new Random();

                if (t.Name == "First")
                {

                    uiContext.Send(d => progressBar1.Minimum = 0, null);
                    uiContext.Send(d => progressBar1.Maximum = 100, null);
                    uiContext.Send(d => progressBar1.Value = 0, null);

                    while (!event_for_stop1.WaitOne(0))
                    {
                        event_for_suspend1.WaitOne();

                        int value = rnd.Next(0, 101);

                        uiContext.Send(d => progressBar1.Value = (int)d, value);

                        Thread.Sleep(50);
                    }
                }

                else if (t.Name == "Second")
                {
                    uiContext.Send(d => progressBar2.Minimum = 0, null);
                    uiContext.Send(d => progressBar2.Maximum = 100, null);
                    uiContext.Send(d => progressBar2.Value = 0, null);

                    while (!event_for_stop2.WaitOne(0))
                    {
                        event_for_suspend2.WaitOne();

                        int value = rnd.Next(0, 101);

                        uiContext.Send(d => progressBar2.Value = (int)d, value);

                        Thread.Sleep(50);
                    }
                }

                else if (t.Name == "Third")
                {
                    uiContext.Send(d => progressBar3.Minimum = 0, null);
                    uiContext.Send(d => progressBar3.Maximum = 100, null);
                    uiContext.Send(d => progressBar3.Value = 0, null);

                    while (!event_for_stop3.WaitOne(0))
                    {
                        event_for_suspend3.WaitOne();

                        int value = rnd.Next(0, 101);

                        uiContext.Send(d => progressBar3.Value = (int)d, value);

                        Thread.Sleep(50);
                    }
                }
            }

            catch(Exception ex)
            {
                uiContext.Post(d=>MessageBox.Show(ex.Message), null);
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void progressBar3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) 
            {
                event_for_stop1.Reset();
    
            ThreadStart MethodThread = new ThreadStart(ThreadFunk);
           
            Thread th1 = new Thread(MethodThread);
            th1.Name = "First";
            th1.IsBackground = true;
            
            th1.Start();
            checkBox1.Text = "Зупинити 1-й потік";

            }
            else
            {
                event_for_stop1.Set();
                uiContext.Post(d => progressBar1.Value = 0, null);
                checkBox1.Text = "Запустити потік";
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                event_for_stop2.Reset();

                ThreadStart MethodThread = new ThreadStart(ThreadFunk);
               
                Thread th2 = new Thread(MethodThread);
                th2.Name = "Second";
                th2.IsBackground = true;
                
                th2.Start();
                checkBox2.Text = "Зупинити потік";

            }
            else
            {
                event_for_stop2.Set();
                uiContext.Post(d => progressBar2.Value = 0, null);
                checkBox2.Text = "Запустити потік";
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                event_for_stop3.Reset();

                ThreadStart MethodThread = new ThreadStart(ThreadFunk);
                
                Thread th3 = new Thread(MethodThread);
                th3.Name = "Third";
                th3.IsBackground = true;
              
                th3.Start();
                checkBox3.Text = "Зупинити потік";

            }
            else
            {
                event_for_stop3.Set();
                uiContext.Post(d => progressBar3.Value = 0, null);
                checkBox3.Text = "Запустити потік";
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                event_for_suspend1.Reset();
                checkBox4.Text = "Відновити потік";
            }
            else
            {
                event_for_suspend1.Set();
                checkBox4.Text = "Призупинити потік";
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                event_for_suspend2.Reset();
                checkBox5.Text = "Відновити потік";
            }
            else
            {
                event_for_suspend2.Set();
                checkBox5.Text = "Призупинити потік";
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                event_for_suspend3.Reset();
                checkBox6.Text = "Відновити потік";
            }
            else
            {
                event_for_suspend3.Set();
                checkBox6.Text = "Призупинити потік";
            }
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {

        }

      
    }
}
