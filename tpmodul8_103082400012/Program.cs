namespace tpmodul8_103082400012
{
    public class Program
    {
        static void Main(string[] args)
        {
            CovidConfig config = CovidConfig.Load();

            Console.WriteLine("Sistem Pengecekan Kesehatan Gedung\n");

            Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai <{config.satuan_suhu.ToUpper()}> : ");
            double suhu = Double.Parse(Console.ReadLine() ?? "");

            Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala deman? ");
            string inputHari = Console.ReadLine() ?? "";

            if (!int.TryParse(inputHari, out int hariDemam))
            {
                Console.WriteLine("[ERROR] Input hari tidak valid.");
                return;
            }

            Console.WriteLine();

            bool suhuAman = false;
            bool hariAman = false;

            if (config.satuan_suhu.ToLower() == "celcius")
            {
                suhuAman = suhu >= 36.5 && suhu <= 37.5;
            }
            else if (config.satuan_suhu.ToLower() == "fahrenheit")
            {
                suhuAman = suhu >= 97.7 && suhu <= 99.5;
            }

            hariAman = hariDemam < config.batas_hari_deman;

            if (suhuAman && hariAman)
            {
                Console.WriteLine(config.pesan_diterima);
            }
            else
            {
                Console.WriteLine(config.pesan_ditolak);

                if (!suhuAman)
                {
                    if (config.satuan_suhu.ToLower() == "celcius")
                        Console.WriteLine($"  - Suhu {suhu}°C tidak dalam range normal (36.5 - 37.5°C).");
                    else
                        Console.WriteLine($"  - Suhu {suhu}°F tidak dalam range normal (97.7 - 99.5°F).");
                }

                if (!hariAman)
                {
                    Console.WriteLine($"  - Hari demam ({hariDemam} hari) melebihi batas ({config.batas_hari_deman} hari).");
                }
            }

            Console.WriteLine();

            config.UbahSatuan();
            Console.WriteLine($"[INFO] Satuan suhu sekarang: {config.satuan_suhu}");

            Console.WriteLine("\n=== Program selesai. ===");
        }
    }

}