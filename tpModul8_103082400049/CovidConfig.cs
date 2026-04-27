using System;
using System.IO;
using System.Text.Json;

namespace tpmodul8_13012400049
{
    public class CovidConfig
    {
        public string satuan_suhu { get; set; }
        public int batas_hari_demam { get; set; }
        public string pesan_ditolak { get; set; }
        public string pesan_diterima { get; set; }

        private const string filePath = "covid_config.json";

        public CovidConfig()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string jsonString = File.ReadAllText(filePath);
                    CovidConfig config = JsonSerializer.Deserialize<CovidConfig>(jsonString);

                    this.satuan_suhu = config.satuan_suhu;
                    this.batas_hari_demam = config.batas_hari_demam;
                    this.pesan_ditolak = config.pesan_ditolak;
                    this.pesan_diterima = config.pesan_diterima;
                }
                else
                {
                    SetDefault();
                }
            }
            catch
            {
                SetDefault();
            }
        }

        private void SetDefault()
        {
            satuan_suhu = "celcius";
            batas_hari_demam = 14;
            pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
            pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";
        }

        public void UbahSatuan()
        {
            satuan_suhu = (satuan_suhu == "celcius") ? "fahrenheit" : "celcius";
        }
    }
}