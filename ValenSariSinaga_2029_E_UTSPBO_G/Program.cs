using System;
using System.Collections.Generic;

// abstrak
abstract class OOPWash
{
    public string Pelanggan { get; set; }
    public int Nota { get; set; }
    public string Pakaian { get; set; }

    public abstract int hitungTotalNota();
    public abstract void tampilaninfo();
}


class PesananLaundry
{
    public string OOPWash { get; }

    private <namaPelanggan> _namaPelanggan = new();
    private <idNota> _idnota = new();
    private <jenispakaian> _jenispakaian =new();

    public PesananLaundry(string pesananlaundry)
    {
        PesananLaundry = pesananlaundry;
    }


    public void namaPelanggan(Pelanggan p)
        => _namaPelanggan.Add(p);

    public int idNota()
        => _idNota.Count;

    public void 
    public jenispakaian<> ()
        => jenisPakaian.Add();

    public void tampilansemuainfo()
    {
        int no = 1;
        foreach (Pelanggan p in _tampilaninfo)
        Console.WriteLine($"\nNamapelanggan: {namapelanggan()}");
    }
}


class laundruyKiloan : PesanananLaundry
{
    public string paketcuci { get; set; }

    public Buku(string nama, double harga, string penulis)
    {
        NamaPelanggan = namapelanggan;
        idNota = idnota;
        jenisPakaian = JenisPkaian;
    }
}
