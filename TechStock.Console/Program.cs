using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
using TechStock.Core.Entities;
using TechStock.Data.Repositories;


namespace TechStock
{
    class Program
    {

        static async Task Main(string[] args)
        {
            string connectionString = "Host=localhost;Port=5432;Database=TechStockDb;Username=postgres;Password=1234";

            var productRepo = new PostgresProductRepository(connectionString);
            var categoriesRepo = new PostgresCategoriesRepository(connectionString);

            IEnumerable<Category> categories = await categoriesRepo.GetAllCategoriesAsync();

            bool isContaintsCategory( string categoryName)
            {
                foreach (var c in categories)
                {
                    if(c.Name == categoryName)
                    {
                        return false;
                    }
                }
                return true;
            }

            static async Task UrunleriListele(PostgresProductRepository productRepo)
            {
                IEnumerable<Product> products = await productRepo.GetAllProductsAsync();
                Console.WriteLine("\n--- Ürün Listesi ---");
                foreach (var p in products)
                {
                    Console.WriteLine($"ID: {p.Id}, Ad: {p.Name}, Barkod: {p.Barcode}, Fiyat: {p.Price}, Stok: {p.StockQuantity}, Kategori: {p.CategoryName}git ");
                }
                Console.WriteLine("--------------------\n");
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
            static async Task UrunEkle(PostgresProductRepository productRepo)
            {
                Console.WriteLine("\n--- Yeni Ürün Ekle ---");
                Console.Write("Ad: ");
                string name = Console.ReadLine();
                Console.Write("Barkod: ");
                string barcode = Console.ReadLine();
                Console.Write("Fiyat: ");
                decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("Stok Miktarı: ");
                int stockQuantity = int.Parse(Console.ReadLine());
                Console.Write("Kategori ID: ");
                int categoryId = int.Parse(Console.ReadLine());
                var newProduct = new Product
                {
                    Name = name,
                    Barcode = barcode,
                    Price = price,
                    StockQuantity = stockQuantity,
                    CategoryId = categoryId
                };
                await productRepo.AddProductAsync(newProduct);
                Console.WriteLine("Ürün başarıyla eklendi!");
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }

            static async Task UrunGuncelle(PostgresProductRepository productRepo)
            {
                Console.WriteLine("\n--- Ürün Güncelle ---");
                Console.Write("Güncellenecek Ürün ID'si: ");
                int id = int.Parse(Console.ReadLine());
                Product existingProduct = await productRepo.GetProductByIdAsync(id);
                if (existingProduct == null)
                {
                    Console.WriteLine("Ürün bulunamadı!");
                    Console.WriteLine("Devam etmek için bir tuşa basın...");
                    Console.ReadKey();
                    return;
                }
                Console.Write($"Ad ({existingProduct.Name}): ");
                string name = Console.ReadLine();
                Console.Write($"Barkod ({existingProduct.Barcode}): ");
                string barcode = Console.ReadLine();
                Console.Write($"Fiyat ({existingProduct.Price}): ");
                decimal price = decimal.Parse(Console.ReadLine());
                Console.Write($"Stok Miktarı ({existingProduct.StockQuantity}): ");
                int stockQuantity = int.Parse(Console.ReadLine());
                existingProduct.Name = string.IsNullOrEmpty(name) ? existingProduct.Name : name;
                existingProduct.Barcode = string.IsNullOrEmpty(barcode) ? existingProduct.Barcode : barcode;
                existingProduct.Price = price != 0 ? price : existingProduct.Price;
                existingProduct.StockQuantity = stockQuantity != 0 ? stockQuantity : existingProduct.StockQuantity;
                await productRepo.UpdateProductAsync(existingProduct);
                Console.WriteLine("Ürün başarıyla güncellendi!");
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
            async Task UrunSil(PostgresProductRepository productRepo)
            {
                Console.WriteLine("\n--- Ürün Sil ---");
                Console.Write("Silinecek Ürün ID'si: ");
                int id = int.Parse(Console.ReadLine());
                Product existingProduct = await productRepo.GetProductByIdAsync(id);
                if (existingProduct == null)
                {
                    Console.WriteLine("Ürün bulunamadı!");
                    Console.WriteLine("Devam etmek için bir tuşa basın...");
                    Console.ReadKey();
                    return;
                }
                await productRepo.DeleteProductAsync(id);
                Console.WriteLine("Ürün başarıyla silindi!");
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }


            bool devamEt = true;
            while (devamEt)
            {
                Console.Clear(); // Ekranı temizle ki her seferinde tertemiz bir menü gelsin
                Console.WriteLine("=== TECHSTOCK DEPO YÖNETİM SİSTEMİ ===");
                Console.WriteLine("1) Tüm Ürünleri Listele");
                Console.WriteLine("2) Yeni Ürün Ekle");
                Console.WriteLine("3) Ürün Güncelle (Fiyat/Stok)");
                Console.WriteLine("4) Ürün Sil");
                Console.WriteLine("0) Çıkış");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        await UrunleriListele(productRepo);
                        break;
                    case "2":
                        await UrunEkle(productRepo);
                        break;
                    case "3":
                        await UrunGuncelle(productRepo);
                  
                        break;
                    case "4":
                        await UrunSil(productRepo);
                        break;
                    case "0":
                        devamEt = false;
                        Console.WriteLine("Çıkış yapılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen tekrar deneyin.");
                        Console.WriteLine("Devam etmek için bir tuşa basın...");
                        Console.ReadKey();
                        break;

                }
            }

          
        }
    }
}