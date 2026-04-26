using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace tpmodul8_103082400012
{
    public class CovidConfig
    {
        public string satuan_suhu { get; set; } = "celcius";
        public int batas_hari_deman { get; set; } = 14;
        public string pesan_ditolak { get; set; } = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
        public string pesan_diterima { get; set; } = "Anda dipersilahkan untuk masuk ke dalam gedung ini";

        private static readonly string configFilePath = "covid_config.json";

        public static CovidConfig Load()
        {
            CovidConfig defaultConfig = new CovidConfig();

            if (!File.Exists(configFilePath))
            {
                Console.WriteLine("[INFO] File config tidak ditemukan. Menggunakan nilai default.");
                return defaultConfig;
            }

            try
            {
                string jsonString = File.ReadAllText(configFilePath);
                CovidConfig? loadedConfig = JsonSerializer.Deserialize<CovidConfig>(jsonString);

                if (loadedConfig == null)
                {
                    Console.WriteLine("[INFO] File config tidak valid. Menggunakan nilai default.");
                    return defaultConfig;
                }

                if (string.IsNullOrEmpty(loadedConfig.satuan_suhu))
                    defaultConfig.satuan_suhu = loadedConfig.satuan_suhu;

                if (loadedConfig.batas_hari_deman <= 0)
                    defaultConfig.batas_hari_deman = loadedConfig.batas_hari_deman;

                if (string.IsNullOrEmpty(loadedConfig.pesan_ditolak))
                    defaultConfig.pesan_ditolak = loadedConfig.pesan_ditolak;

                if (string.IsNullOrEmpty(loadedConfig.pesan_diterima))
                    defaultConfig.pesan_diterima = loadedConfig.pesan_diterima;


                return loadedConfig;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Gagal membaca config: {ex.Message}. Menggunakan nilai default.");
                return defaultConfig;
            }
        }
        public void UbahSatuan()
        {
            if (satuan_suhu.ToLower() == "celcius")
            {
                satuan_suhu = "fahrenheit";
                Console.WriteLine("[INFO] Satuan suhu diubah dari celcius ke fahrenheit.");
            }
            else if (satuan_suhu.ToLower() == "fahrenheit")
            {
                satuan_suhu = "celcius";
                Console.WriteLine("[INFO] Satuan suhu diubah dari fahrenheit ke celcius.");
            }
            else
            {
                Console.WriteLine($"[WARNING] Satuan suhu tidak dikenal: {satuan_suhu}");
            }
        }
    }
}
