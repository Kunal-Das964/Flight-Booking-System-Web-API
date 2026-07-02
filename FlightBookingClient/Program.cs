using FlightBookingClient.MenuHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightBookingClient
{
    internal class Program
    {
        public static async Task Main()
        {
            Menu menu = new Menu();

            await menu.DisplayMenuAsync();
        }
    }
}
