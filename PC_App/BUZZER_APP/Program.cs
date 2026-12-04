using System;
using System.Threading;
using System.Windows.Forms;
using Windows.ApplicationModel.Activation;

namespace BUZZER_APP
{
    class Program
    {
        static Mutex mutex = new Mutex(true, "{bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb}");

        [STAThread]
        static void Main(string[] args)
        {
            // Run main
            if (mutex.WaitOne(TimeSpan.Zero, true)) // check for single instance
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                mutex.ReleaseMutex();


                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                //Application.Run(new Splash_screen());

                //new Thread(() =>
                //{
                //    Thread.CurrentThread.IsBackground = true;
                //    /* run your code here */
                //    Application.Run(new Splash_screen());
                //}).Start();

                Application.Run(new MainDialog());
            }

        }
        
    }
}
