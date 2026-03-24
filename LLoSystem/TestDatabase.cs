using Microsoft.Data.Sqlite;
using System;

class Program
{
    static void Main(string[] args)
    {
        using (var connection = new SqliteConnection("Data Source=LLOActivity.db"))
        {
            connection.Open();
            
            // 检查所有表是否存在
            var tables = new[] { "活动总系统", "地区", "主办方", "LLO_活动", "参与者", "查看记录" };
            
            foreach (var table in tables)
            {
                var command = connection.CreateCommand();
                command.CommandText = $"SELECT name FROM sqlite_master WHERE type='table' AND name='{table}';";
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.WriteLine($"表 '{table}' 存在");
                    }
                    else
                    {
                        Console.WriteLine($"表 '{table}' 不存在");
                    }
                }
            }
            
            // 检查主办方表结构
            var sponsorCommand = connection.CreateCommand();
            sponsorCommand.CommandText = "PRAGMA table_info(主办方);";
            
            Console.WriteLine("\n主办方表结构:");
            using (var reader = sponsorCommand.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"列名: {reader["name"]}, 类型: {reader["type"]}, 非空: {reader["notnull"]}");
                }
            }
        }
        
        Console.WriteLine("\n按任意键退出...");
        Console.ReadKey();
    }
}