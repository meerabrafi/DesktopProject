using DesktopProject.Admin;
using DesktopProject.Booking;

namespace DesktopProject
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            bookingform booking = new bookingform();
            booking.Show();
            adminform admin = new adminform();
            admin.Show();
            Passengers passenger = new Passengers();
            passenger.Show();
          

            Application.Run(new Flights());
        }
    }
}