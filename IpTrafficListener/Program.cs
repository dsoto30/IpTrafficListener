using SharpPcap;


namespace IpTrafficListener
{
    class Program
    {
        static void Main(string[] args)
        {
            var ver = Pcap.Version;
            Console.WriteLine($"SharpPcap Version: {ver}");


            var devices = CaptureDeviceList.Instance;


            if (devices.Count < 1)
            {
                Console.WriteLine("No devices were found on this machine");
                return;
            }



            Console.WriteLine("The following devices are available on this machine:");

            foreach (var dev in devices)
                            {
                Console.WriteLine($"{dev.ToString()}");
            }

            Console.WriteLine("Hit enter to exit...");
            Console.ReadLine();

        }
    }
}