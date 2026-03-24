using Microsoft.Data.Sqlite;
using System;

class Program
{
    static void Main(string[] args)
    {
        string dbPath = "../LLOActivity.db";
        
        using (var connection = new SqliteConnection($"Data Source={dbPath}"))
        {
            connection.Open();
            
            // 检查所有表是否存在
            var tables = new[] { "活动总系统", "地区", "主办方", "LLO_活动", "参与者", "查看记录" };
            
            Console.WriteLine("检查数据库表结构:");
            Console.WriteLine("======================");
            
            foreach (var table in tables)
            {
                var command = connection.CreateCommand();
                command.CommandText = $"SELECT name FROM sqlite_master WHERE type='table' AND name='{table}';";
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.WriteLine($"✓ 表 '{table}' 存在");
                    }
                    else
                    {
                        Console.WriteLine($"✗ 表 '{table}' 不存在");
                    }
                }
            }
            
            // 检查主办方表结构
            Console.WriteLine("\n主办方表结构:");
            Console.WriteLine("======================");
            var sponsorCommand = connection.CreateCommand();
            sponsorCommand.CommandText = "PRAGMA table_info(主办方);";
            
            using (var reader = sponsorCommand.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"列名: {reader["name"]}, 类型: {reader["type"]}, 非空: {reader["notnull"]}");
                }
            }
            
            // 检查是否有数据
            Console.WriteLine("\n检查数据:");
            Console.WriteLine("======================");
            var countCommand = connection.CreateCommand();
            countCommand.CommandText = "SELECT COUNT(*) FROM 主办方;";
            int sponsorCount = Convert.ToInt32(countCommand.ExecuteScalar());
            Console.WriteLine($"主办方表中的记录数: {sponsorCount}");
        }
        
        Console.WriteLine("\n测试完成！");
        Console.WriteLine("按任意键退出...");
        Console.ReadKey();
    }
}