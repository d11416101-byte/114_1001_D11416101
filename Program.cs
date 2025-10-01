using System;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// C# 12 / .NET 8 變數與資料類型範例

partial class Program
{
    static void Main()
    {
        // 1. 整數型別 int
        int a = 10;
        Console.WriteLine($"int: {a}");

        // 2. 浮點型別 double
        double b = 3.14;
        Console.WriteLine($"double: {b}");

        // 3. 浮點型別 float
        float c = 2.71f;
        Console.WriteLine($"float: {c}");

        // 4. 字元型別 char
        char d = 'A';
        Console.WriteLine($"char: {d}");

        // 5. 布林型別 bool
        bool e = true;
        Console.WriteLine($"bool: {e}");

        // 6. 字串型別 string
        string f = "Hello";
        Console.WriteLine($"string: {f}");

        // 7. 長整數 long
        long g = 1234567890L;
        Console.WriteLine($"long: {g}");

        // 8. 短整數 short
        short h = 32000;
        Console.WriteLine($"short: {h}");

        // 9. 無號整數 uint
        uint i = 100u;
        Console.WriteLine($"uint: {i}");

        // 10. 無號長整數 ulong
        ulong j = 1234567890123456789UL;
        Console.WriteLine($"ulong: {j}");

        // 11. 無號短整數 ushort
        ushort k = 65000;
        Console.WriteLine($"ushort: {k}");

        // 12. 位元組 byte
        byte l = 255;
        Console.WriteLine($"byte: {l}");

        // 13. 有號位元組 sbyte
        sbyte m = -128;
        Console.WriteLine($"sbyte: {m}");

        // 14. decimal 型別
        decimal n = 99.99m;
        Console.WriteLine($"decimal: {n}");

        // 15. 常數 const
        const int o = 5;
        Console.WriteLine($"const int: {o}");

        // 16. 變數宣告後賦值
        int p;
        p = 20;
        Console.WriteLine($"宣告後賦值: {p}");

        // 17. 多重宣告
        int q = 1, r = 2, s = 3;
        Console.WriteLine($"多重宣告: {q}, {r}, {s}");

        // 18. 算術運算
        int t = 5 + 3;
        Console.WriteLine($"加法: {t}");

        // 19. 減法
        int u = 10 - 4;
        Console.WriteLine($"減法: {u}");

        // 20. 乘法
        int v = 6 * 7;
        Console.WriteLine($"乘法: {v}");

        // 21. 除法
        int w = 20 / 4;
        Console.WriteLine($"除法: {w}");

        // 22. 餘數
        int x = 17 % 3;
        Console.WriteLine($"餘數: {x}");

        // 23. 自增
        int y = 10;
        y++;
        Console.WriteLine($"自增: {y}");

        // 24. 自減
        int z = 10;
        z--;
        Console.WriteLine($"自減: {z}");

        // 25. 賦值運算
        int aa = 5;
        aa += 3;
        Console.WriteLine($"+= 運算: {aa}");

        // 26. 型別轉換 (int to double)
        int bb = 8;
        double cc = bb;
        Console.WriteLine($"int to double: {cc}");

        // 27. 型別轉換 (double to int)
        double dd = 9.99;
        int ee = (int)dd;
        Console.WriteLine($"double to int: {ee}");

        // 28. 隱式型別 var
        var ff = 100;
        Console.WriteLine($"var: {ff}");

        // 29. 字串串接
        string gg = "資管" + "系";
        Console.WriteLine($"字串串接: {gg}");

        // 30. 字串插值
        string hh = $"Hello, {gg}";
        Console.WriteLine($"字串插值: {hh}");

        // 31. 字串長度
        string ii = "Hello";
        Console.WriteLine($"字串長度: {ii.Length}");

        // 32. 字串轉大寫
        Console.WriteLine($"大寫: {ii.ToUpper()}");

        // 33. 字串轉小寫
        Console.WriteLine($"小寫: {ii.ToLower()}");

        // 34. 字串分割
        string jj = "A,B,C";
        string[] kk = jj.Split(',');
        Console.WriteLine($"分割: {kk[0]}, {kk[1]}, {kk[2]}");

        // 35. 字串取代
        string ll = "資管系";
        Console.WriteLine($"取代: {ll.Replace("資管", "資訊")}");

        // 36. 陣列宣告
        int[] mm = { 1, 2, 3 };
        Console.WriteLine($"陣列: {mm[0]}, {mm[1]}, {mm[2]}");

        // 37. 陣列長度
        Console.WriteLine($"陣列長度: {mm.Length}");

        // 38. 二維陣列
        int[,] nn = { { 1, 2 }, { 3, 4 } };
        Console.WriteLine($"二維陣列: {nn[0, 1]}");

        // 39. 物件宣告
        Student stu = new Student();
        stu.Name = "SU3";
        stu.Age = 20;
        Console.WriteLine($"物件: {stu.Name}, {stu.Age}");

        // 40. 列舉 enum
        Level lv = Level.High;
        Console.WriteLine($"列舉: {lv}");

        // 41. Nullable 型別
        int? oo = null;
        Console.WriteLine($"Nullable: {oo}");

        // 42. 判斷 Nullable 是否有值
        Console.WriteLine($"HasValue: {oo.HasValue}");

        // 43. 使用 default 關鍵字
        int pp = default;
        Console.WriteLine($"default int: {pp}");

        // 44. 使用 var 推斷型別
        var qq = "Hello";
        Console.WriteLine($"var string: {qq}");

        // 45. 使用 dynamic 型別
        dynamic rr = 123;
        Console.WriteLine($"dynamic: {rr}");

        // 46. 轉型為 string
        int ss = 456;
        string tt = ss.ToString();
        Console.WriteLine($"int to string: {tt}");

        // 47. 轉型為 int
        string uu = "789";
        int vv = int.Parse(uu);
        Console.WriteLine($"string to int: {vv}");

        // 48. TryParse 安全轉型
        string ww = "abc";
        bool ok = int.TryParse(ww, out int xx2);
        Console.WriteLine($"TryParse: {ok}");

        // 49. 使用 object 型別
        object yy = "資管";
        Console.WriteLine($"object: {yy}");

        // 50. 使用 const string
        const string zz = "常數字串";
        Console.WriteLine($"const string: {zz}");
    }
}

// 物件類別範例
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
}

// 列舉範例
enum Level
{
    Low,
    Medium,
    High
}
