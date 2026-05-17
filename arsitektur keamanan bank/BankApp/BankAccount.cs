using System;

public class BankAccount
{
    // =====================================================
    // PRIVATE FIELD
    // =====================================================
    // Menyimpan saldo secara aman
    // Tidak bisa diakses langsung dari luar class
    // =====================================================

    private decimal _saldo;

    // =====================================================
    // CONSTRUCTOR
    // =====================================================
    // Digunakan saat object dibuat
    // =====================================================

    public BankAccount(decimal saldoAwal)
    {
        if (saldoAwal < 0)
        {
            Console.WriteLine("Saldo awal tidak boleh negatif.");
            _saldo = 0;
        }
        else
        {
            _saldo = saldoAwal;
        }
    }

    // =====================================================
    // PROPERTY READ ONLY
    // =====================================================
    // Hanya bisa dibaca dari luar
    // Tidak bisa diubah langsung
    // =====================================================

    public decimal Saldo
    {
        get { return _saldo; }
    }

    // =====================================================
    // METHOD SETOR
    // =====================================================
    // Menambahkan saldo
    // =====================================================

    public void Setor(decimal jumlah)
    {
        // Validasi jumlah
        if (jumlah <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[ERROR] Jumlah setor harus lebih dari 0.");
            Console.ResetColor();
            return;
        }

        _saldo += jumlah;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[SUKSES] Berhasil setor Rp{jumlah:N0}");
        Console.ResetColor();
    }

    // =====================================================
    // METHOD TARIK TUNAI
    // =====================================================
    // Mengurangi saldo
    // =====================================================

    public void TarikTunai(decimal jumlah)
    {
        // Validasi jumlah
        if (jumlah <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[ERROR] Jumlah tarik harus lebih dari 0.");
            Console.ResetColor();
            return;
        }

        // Validasi saldo cukup
        if (jumlah > _saldo)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[ERROR] Saldo tidak mencukupi.");
            Console.ResetColor();
            return;
        }

        _saldo -= jumlah;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[SUKSES] Berhasil tarik tunai Rp{jumlah:N0}");
        Console.ResetColor();
    }

    // =====================================================
    // METHOD CEK SALDO
    // =====================================================

    public void TampilkanSaldo()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Saldo saat ini : Rp{_saldo:N0}");
        Console.ResetColor();
    }
}