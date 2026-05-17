using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Sistem Rekening Bank";

        // =====================================================
        // MEMBUAT OBJECT REKENING
        // =====================================================

        BankAccount rekening = new BankAccount(100000);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========================================");
        Console.WriteLine("      SISTEM KEAMANAN REKENING BANK     ");
        Console.WriteLine("========================================");
        Console.ResetColor();

        Console.WriteLine();

        // =====================================================
        // DATA AWAL
        // =====================================================

        Console.WriteLine("DATA AWAL");
        rekening.TampilkanSaldo();

        Console.WriteLine();

        // =====================================================
        // TRANSAKSI NORMAL
        // =====================================================

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("TRANSAKSI NORMAL");
        Console.ResetColor();

        Console.WriteLine();

        rekening.Setor(1300000);
        rekening.TampilkanSaldo();

        Console.WriteLine();

        rekening.TarikTunai(500000);
        rekening.TampilkanSaldo();

        Console.WriteLine();

        // =====================================================
        // UJI KEAMANAN SISTEM
        // =====================================================

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("UJI KEAMANAN SISTEM");
        Console.ResetColor();

        Console.WriteLine();

        // -----------------------------------------------------
        // Uji setor negatif
        // -----------------------------------------------------

        Console.WriteLine("[1] Mencoba setor negatif");
        rekening.Setor(-10000);
        rekening.TampilkanSaldo();

        Console.WriteLine();

        // -----------------------------------------------------
        // Uji tarik melebihi saldo
        // -----------------------------------------------------

        Console.WriteLine("[2] Mencoba tarik lebih dari saldo");
        rekening.TarikTunai(999999);
        rekening.TampilkanSaldo();

        Console.WriteLine();

        // -----------------------------------------------------
        // Uji tarik negatif
        // -----------------------------------------------------

        Console.WriteLine("[3] Mencoba tarik negatif");
        rekening.TarikTunai(-5000);
        rekening.TampilkanSaldo();

        Console.WriteLine();

        // =====================================================
        // BUKTI ENCAPSULATION
        // =====================================================

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("BUKTI ENCAPSULATION");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine("Saldo tidak bisa diubah langsung.");
        Console.WriteLine("Kode berikut akan ERROR:");

        Console.WriteLine();
        Console.WriteLine("// rekening.Saldo = 1000000;");
        Console.WriteLine();

        Console.WriteLine("Karena property Saldo hanya memiliki GETTER.");

        Console.WriteLine();

        // =====================================================
        // AKHIR PROGRAM
        // =====================================================

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Program selesai.");
        Console.ResetColor();
    }
}