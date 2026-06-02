using System.Buffers;
using System.ComponentModel.Design;

List<Stand> dataStand = new List<Stand>()
{
    new StandOutDoor("Stand OutDoor - 1", 400000),
    new StandOutDoor("Stand OutDoor - 2", 500000),
    new StandInDoor("Stand InDoor  - 1", 700000),
    new StandInDoor("Stand InDoor  - 2", 800000),
    new StandPremium("Stand Premium - 1", 1800000),
    new StandPremium("Stand Premium - 2", 2000000),
};

while (true)
{
    Console.WriteLine("\n=== Moklet Expo Management Center ===");
    Console.WriteLine("\nDaftar Stand Tersedia");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine($"{"Nama Stand",-15} | {"Harga Sewa",-20} | {"Status"}");
    Console.WriteLine("------------------------------------------------------------");
    foreach (var dk in dataStand)
    {
        dk.tampilkanInfo();
    }

    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("\n1. Sewa Stand \n2. Akhiri Sewa Stand \n3. Keluar");

    Console.Write("Pilih Menu :");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Input Nama Stand :");
        string jenis_stand = Console.ReadLine();

        Stand standDicari = dataStand.FirstOrDefault(s => s.NamaStand.Equals(jenis_stand, StringComparison.OrdinalIgnoreCase));

        if (standDicari == null)
        {
            Console.WriteLine("Stand Tidak DItemukan");
        }
        else if (standDicari.IsAvailable) 
        {
            Console.Write("Masukkan Jumlah Hari :");
            int hari = int.Parse(Console.ReadLine());
            
            double total_sewa = standDicari.hitungTotal(hari);

            standDicari.ubahStatus();

            Console.WriteLine($"\nTotal pembayaran sewa : Rp{total_sewa}" );
        }
        else
        {
            Console.Write("\nMaaf, Stand tidak tersedia");
            
        }
    }
    else if (pilihan == "2")
    {
        Console.Write("\nInput Jenis Stand :");
        string jenis_stand = Console.ReadLine();

        var cari_JenisStand = dataStand.FirstOrDefault(ck => string.Equals(ck.NamaStand, jenis_stand, StringComparison.OrdinalIgnoreCase));

        if(cari_JenisStand == null)
        {
            Console.WriteLine("Stand tidak ditemukan");
        }
        else if (!cari_JenisStand.IsAvailable) 
        {
            cari_JenisStand.ubahStatus();

            Console.WriteLine($"Sewa {cari_JenisStand.NamaStand} Berhasil Diakhiri...");
        }
      

    }
    else if (pilihan == "3")
    {
        Console.WriteLine("\nTerimakasih");
        Console.ReadLine();
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan Invalid");
    }
}
 


class Stand
{
    protected string _namaStand;
    protected int _hargaSewaPerHari;
    protected bool _isAvailable;

    public Stand (string nama_Stand, int harga_Sewa)
    {
        _namaStand = nama_Stand;
        _hargaSewaPerHari = harga_Sewa;
        _isAvailable = true;
    }
    public string NamaStand
    {
        get { return _namaStand; }
        set
        {
            if (string.IsNullOrWhiteSpace (value))
            {
                Console.WriteLine("Tidak boleh di kosongi...");
            }
            else
            {                
               _namaStand= value; 
            }
        }
    }
    public int HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Tidak boleh negatif...");
            }
            else
            {
                _hargaSewaPerHari = value;
            }
        }
    }
    public bool IsAvailable
    {
        get { return _isAvailable; }
    }

    public void tampilkanInfo()
    {
        Console.WriteLine(
            $"{NamaStand,15} | Rp {HargaSewaPerHari.ToString("N0"),16} | {(IsAvailable ? "Tersedia" : "Tidak Tersedia")}"
        );
    }

    public void ubahStatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double hitungTotal(int jumlahhari)
    {
        return _hargaSewaPerHari * jumlahhari;
    }
}

class StandOutDoor : Stand
{
    protected double _biayaTenda = 75000;

    public StandOutDoor(string nama_Stand, int harga_Sewa) 
        : base(nama_Stand, harga_Sewa)
    {
    }

    public double biayaTenda
    {
        get { return _biayaTenda;  }
    }
    public override double hitungTotal(int jumlahhari)
    {
        return base.hitungTotal(jumlahhari) + biayaTenda * jumlahhari;
    }
}
class StandInDoor : Stand
{
    protected double _biayaListrik = 100000;

    public StandInDoor(string nama_Stand, int harga_Sewa)
    : base(nama_Stand, harga_Sewa)
    {
    }

    public double BiayaListrik
    { 
        get { return _biayaListrik; }
    }

    public override double hitungTotal(int jumlahhari)
    {
        return base.hitungTotal(jumlahhari) + BiayaListrik * jumlahhari;
    }
}
class StandPremium : Stand
{
    protected double _biayaKeamanan = 300000;

    public StandPremium (string nama_Stand, int harga_Sewa) 
        : base(nama_Stand, harga_Sewa)
    {
    }

    public double BiayaKeamanan
    {
        get { return _biayaKeamanan; }
    }

    public override double hitungTotal(int jumlahhari)
    {
        return base.hitungTotal(jumlahhari) + BiayaKeamanan;
    }
}
