using OOPLib;
using System;
using System.Numerics;

namespace OOPLib
{
    public class PinjamBuku
    {
        private string namaAnggota
        { get; set; }
        private int idAnggota
        { get; set; }
        private string judulBuku
        { get; set; }

        public void tampilInfo(string namaAnggota, int idAnggota, string judulBuku)
        {
            this.namaAnggota = namaAnggota;
            this.idAnggota = idAnggota;
            this.judulBuku = judulBuku;
            Console.WriteLine($"Anggota : {namaAnggota} | ID : {idAnggota} | Buku : {judulBuku}");
        }

        public class BukuReguler : PinjamBuku
        {
            public int biayaPerHari { get; set; }
        }
        public class BukuRefrensi : PinjamBuku
        {
            public int biayaPerHari { get; set; }

            public int biayaAsuransi { get; set; }

        }

        public override void PinjamBuku(int biayaPerHari,
                                        int lamaHari)
        {
            int total = lamaHari * biayaPerHari;
        }
    }

    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Anggota: Joko | ID: A102 | Buku: Ensiklopedia" +
                "Total Biaya: Rp 50000");
        }
    }
}