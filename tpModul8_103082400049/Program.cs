using System;
using tpmodul8_13012400049;

namespace tpmodul8_130124000049
{
    class Program
    {
        static void Main(string[] args)
        {
            CovidConfig config = new CovidConfig();

            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}");
                double suhuInput = double.Parse(Console.ReadLine());

                Console.WriteLine("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam?");
                int hariInput = int.Parse(Console.ReadLine());

                bool suhuValid = false;
                if (config.satuan_suhu == "celcius")
                {
                    suhuValid = (suhuInput >= 36.5 && suhuInput <= 37.5);
                }
                else if (config.satuan_suhu == "fahrenheit")
                {
                    suhuValid = (suhuInput >= 97.7 && suhuInput <= 99.5);
                }

                bool hariValid = (hariInput < config.batas_hari_demam);

                if (suhuValid && hariValid)
                {
                    Console.WriteLine(config.pesan_diterima);
                }
                else
                {
                    Console.WriteLine(config.pesan_ditolak);
                }

                if (i == 0)
                {
                    config.UbahSatuan();
                    Console.WriteLine("\n--- Mengubah Satuan Suhu... ---\n");
                }
            }
        }
    }
}