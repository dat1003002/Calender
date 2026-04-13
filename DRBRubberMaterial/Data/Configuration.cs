using System;
using System.Configuration;
using Microsoft.EntityFrameworkCore;

namespace DRBRubberMaterial.Data
{
    public class Configuration
    {
        private static Configuration _instance;
        private string _connectionString;

        public static Configuration Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Configuration();
                }
                return _instance;
            }
        }

        private Configuration()
        {
            LoadConnectionString();
        }

        private void LoadConnectionString()
        {
            try
            {
                _connectionString = ConfigurationManager
                    .ConnectionStrings["QLCalender"]?.ConnectionString;

                if (string.IsNullOrEmpty(_connectionString))
                {
                    throw new ConfigurationErrorsException(
                        "Không tìm thấy connection string 'DRB' trong App.config");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi đọc chuỗi kết nối: " + ex.Message, ex);
            }
        }

        public string GetConnectionString()
        {
            return _connectionString;
        }

        public AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            return new AppDbContext(options);
        }
    }
}
